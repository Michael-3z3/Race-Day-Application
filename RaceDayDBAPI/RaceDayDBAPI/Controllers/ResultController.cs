using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using RaceDayDBAPI.Interfaces;
using RaceDayDBAPI.Models;
using RaceDayDBAPI.Helpers;

namespace RaceDayDBAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResultController : ControllerBase
    {
        private readonly IResultService _resultService;
        private readonly IEnrollmentService _enrollmentService;
        private readonly IEventService _eventService;
        private readonly IOrganiserService _organiserService;
        private readonly IEventCategoriesService _eventCategoriesService;
        private readonly IParticipantService _participantService;

        public ResultController(IResultService resultService,
            IEnrollmentService enrollmentService,
            IEventService eventService,
            IOrganiserService organiserService,
            IEventCategoriesService eventCategoriesService,
            IParticipantService participantService)
        {
            _resultService = resultService;
            _enrollmentService = enrollmentService;
            _eventService = eventService;
            _organiserService = organiserService;
            _eventCategoriesService = eventCategoriesService;
            _participantService = participantService;
        }

        [Authorize]
        [HttpGet]
        public async Task<ActionResult> GetAllResults()
        {
            string? currentUserIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole("Admin");

            IEnumerable<Result> results = await _resultService.GetAllResultsAsync();

            if (isAdmin)
            {
                return Ok(results);
            }

            if (User.IsInRole("Organiser"))
            {
                // Return results only for enrolments that belong to events owned by this organiser
                if (!int.TryParse(currentUserIdClaim, out int currentUserId)) return Forbid();
                List<Result> organiserResults = new List<Result>();
                foreach (Result res in results)
                {
                    Enrollment? enrollment = await _enrollmentService.GetEnrollmentByIdAsync(res.EnrollmentId);
                    if (enrollment == null) continue;
                    EventCategories? ec = await _eventCategoriesService.GetEventCategoryByIdAsync(enrollment.EventCategoriesId);
                    if (ec == null) continue;
                    Event? ev = await _eventService.GetEventByIdAsync(ec.EventId);
                    if (ev == null) continue;
                    Organiser? organiser = await _organiserService.GetOrganiserById(ev.OrganiserId);
                    if (organiser == null) continue;
                    if (organiser.UserId == currentUserId)
                    {
                        organiserResults.Add(res);
                    }
                }
                return Ok(organiserResults);
            }

            if (User.IsInRole("Participant"))
            {
                if (!int.TryParse(currentUserIdClaim, out int currentUserId)) return Forbid();
                List<Result> participantResults = new List<Result>();
                foreach (Result res in results)
                {
                    Enrollment? enrollment = await _enrollmentService.GetEnrollmentByIdAsync(res.EnrollmentId);
                    if (enrollment == null) continue;
                    Participant? participant = await _participantService.GetParticipantById(enrollment.ParticipantId);
                    if (participant != null && participant.UserId == currentUserId)
                    {
                        participantResults.Add(res);
                    }
                }
                return Ok(participantResults);
            }

            return Forbid();
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult> GetResultById(int id)
        {
            Result? result = await _resultService.GetResultByIdAsync(id);
            if (result == null) return NotFound();

            string? currentUserIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole("Admin");

            if (isAdmin) return Ok(result);

            Enrollment? enrollment = await _enrollmentService.GetEnrollmentByIdAsync(result.EnrollmentId);
            if (enrollment == null) return NotFound();

            // Participant can view their own results
            if (User.IsInRole("Participant"))
            {
                if (!int.TryParse(currentUserIdClaim, out int currentUserId)) return Forbid();
                Participant? participant = await _participantService.GetParticipantById(enrollment.ParticipantId);
                if (participant != null && participant.UserId == currentUserId) return Ok(result);
                return Forbid();
            }

            // Organiser can view results for their events
            if (User.IsInRole("Organiser"))
            {
                EventCategories? ec = await _eventCategoriesService.GetEventCategoryByIdAsync(enrollment.EventCategoriesId);
                if (ec == null) return NotFound();
                Event? ev = await _eventService.GetEventByIdAsync(ec.EventId);
                if (ev == null) return NotFound();
                Organiser? organiser = await _organiserService.GetOrganiserById(ev.OrganiserId);
                if (organiser == null) return NotFound();
                if (!this.IsAdminOrOwner(organiser.UserId)) return Forbid();
                return Ok(result);
            }

            return Forbid();
        }

        [Authorize(Roles = "Admin,Organiser")]
        [HttpPost]
        public async Task<ActionResult> CreateResult([FromBody] Result result)
        {
            // Organiser must own the event for the enrollment
            string? currentUserIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole("Admin");

            Enrollment? enrollment = await _enrollmentService.GetEnrollmentByIdAsync(result.EnrollmentId);
            if (enrollment == null) return BadRequest();

            EventCategories? ec = await _eventCategoriesService.GetEventCategoryByIdAsync(enrollment.EventCategoriesId);
            if (ec == null) return BadRequest();

            Event? ev = await _eventService.GetEventByIdAsync(ec.EventId);
            if (ev == null) return BadRequest();

            Organiser? organiser = await _organiserService.GetOrganiserById(ev.OrganiserId);
            if (organiser == null) return BadRequest();

            if (!isAdmin && !this.IsAdminOrOwner(organiser.UserId)) return Forbid();

            Result? createdResult = await _resultService.CreateResultAsync(result);
            if (createdResult == null) return BadRequest();
            return CreatedAtAction(nameof(GetResultById), new { id = createdResult.ResultId }, createdResult);
        }

        [Authorize(Roles = "Admin,Organiser")]
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateResult(int id, [FromBody] Result result)
        {
            Result? existingResult = await _resultService.GetResultByIdAsync(id);
            if (existingResult == null) return NotFound();

            Enrollment? enrollment = await _enrollmentService.GetEnrollmentByIdAsync(existingResult.EnrollmentId);
            if (enrollment == null) return NotFound();

            EventCategories? ec = await _eventCategoriesService.GetEventCategoryByIdAsync(enrollment.EventCategoriesId);
            if (ec == null) return NotFound();

            Event? ev = await _eventService.GetEventByIdAsync(ec.EventId);
            if (ev == null) return NotFound();

            Organiser? organiser = await _organiserService.GetOrganiserById(ev.OrganiserId);
            if (organiser == null) return NotFound();

            bool isAdmin = User.IsInRole("Admin");
            if (!isAdmin && !this.IsAdminOrOwner(organiser.UserId)) return Forbid();

            Result? updatedResult = await _resultService.UpdateResultAsync(id, result);
            if (updatedResult == null) return NotFound("Unable to find ID!");
            return Ok(updatedResult);
        }

        [Authorize(Roles = "Admin,Organiser")]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteResult(int id)
        {
            Result? existing = await _resultService.GetResultByIdAsync(id);
            if (existing == null) return NotFound();

            Enrollment? enrollment = await _enrollmentService.GetEnrollmentByIdAsync(existing.EnrollmentId);
            if (enrollment == null) return NotFound();

            EventCategories? ec = await _eventCategoriesService.GetEventCategoryByIdAsync(enrollment.EventCategoriesId);
            if (ec == null) return NotFound();

            Event? ev = await _eventService.GetEventByIdAsync(ec.EventId);
            if (ev == null) return NotFound();

            Organiser? organiser = await _organiserService.GetOrganiserById(ev.OrganiserId);
            if (organiser == null) return NotFound();

            bool isAdmin = User.IsInRole("Admin");
            if (!isAdmin && !this.IsAdminOrOwner(organiser.UserId)) return Forbid();

            bool deleted = await _resultService.DeleteResultAsync(id);
            if (!deleted) return NotFound("Unable to find ID!");
            return StatusCode(204);
        }
    }
}
