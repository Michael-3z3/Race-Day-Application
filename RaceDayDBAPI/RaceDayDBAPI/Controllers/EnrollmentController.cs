using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using RaceDayDBAPI.Interfaces;
using RaceDayDBAPI.Helpers;
using RaceDayDBAPI.Interfaces;
using RaceDayDBAPI.Models;

namespace RaceDayDBAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;
        private readonly IParticipantService _participantService;

        public EnrollmentController(IEnrollmentService enrollmentService, IParticipantService participantService)
        {
            _enrollmentService = enrollmentService;
            _participantService = participantService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEnrollments()
        {
            IEnumerable<Enrollment> enrollments = await _enrollmentService.GetAllEnrollmentsAsync();
            return Ok(enrollments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEnrollmentById(int id)
        {
            Enrollment? enrollment = await _enrollmentService.GetEnrollmentByIdAsync(id);
            if (enrollment == null)
            {
                return NotFound();
            }
            return Ok(enrollment);
        }
        // Participants (or Admin) can create enrollments for themselves
        [Authorize(Roles = "Admin,Participant")]
        [HttpPost]
        public async Task<IActionResult> CreateEnrollment([FromBody] Enrollment enrollment)
        {
            // If requester is a participant, verify they are creating an enrollment for their own ParticipantId
            string? currentUserIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole("Admin");

            if (!isAdmin)
            {
                if (!int.TryParse(currentUserIdClaim, out int currentUserId)) return Forbid();
                Participant? participant = await _participantService.GetParticipantById(enrollment.ParticipantId);
                if (participant == null || !this.IsAdminOrOwner(participant.UserId) || participant.UserId != currentUserId) return Forbid();
            }

            Enrollment? createdEnrollment = await _enrollmentService.CreateEnrollmentAsync(enrollment);
            if (createdEnrollment == null)
            {
                return BadRequest();
            }
            return CreatedAtAction(nameof(GetEnrollmentById), new { id = createdEnrollment.EnrollmentId }, createdEnrollment);
        }

        // Admins can update any enrollment. Participants can update their own enrollments.
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEnrollment(int id, [FromBody] Enrollment enrollment)
        {
            string? currentUserIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole("Admin");

            Enrollment? existing = await _enrollmentService.GetEnrollmentByIdAsync(id);
            if (existing == null) return NotFound();

            if (!isAdmin)
            {
                if (!int.TryParse(currentUserIdClaim, out int currentUserId)) return Forbid();
                Participant? participant = await _participantService.GetParticipantById(existing.ParticipantId);
                if (participant == null || participant.UserId != currentUserId) return Forbid();
            }

            Enrollment? updatedEnrollment = await _enrollmentService.UpdateEnrollmentAsync(id, enrollment);
            if (updatedEnrollment == null)
            {
                return BadRequest("The EnrollmentId was either not Found, or there was an error updating the enrollment. " +
                    "Make sure the IDs for both the enrollment and the associated entities are correct.");
            }
            return Ok(updatedEnrollment);
        }

        // Admins can delete any enrollment. Participants can delete their own enrollments.
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEnrollment(int id)
        {
            string? currentUserIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole("Admin");

            Enrollment? existing = await _enrollmentService.GetEnrollmentByIdAsync(id);
            if (existing == null) return NotFound();

            if (!isAdmin)
            {
                if (!int.TryParse(currentUserIdClaim, out int currentUserId)) return Forbid();
                Participant? participant = await _participantService.GetParticipantById(existing.ParticipantId);
                if (participant == null || participant.UserId != currentUserId) return Forbid();
            }

            try
            {
                await _enrollmentService.DeleteEnrollmentAsync(id);
                return StatusCode(204);
            }
            catch (InvalidOperationException)
            {
                return NotFound("The enrollment was not found");
            }
        }
    }
}
