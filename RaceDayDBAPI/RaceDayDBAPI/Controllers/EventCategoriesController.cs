using Microsoft.AspNetCore.Mvc;
using RaceDayDBAPI.Interfaces;
using RaceDayDBAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using RaceDayDBAPI.Interfaces;
using RaceDayDBAPI.Helpers;

namespace RaceDayDBAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventCategoriesController : ControllerBase
    {
        private readonly IEventCategoriesService _eventCategoriesService;
        private readonly IEventService _eventService;
        private readonly IOrganiserService _organiserService;

        public EventCategoriesController(IEventCategoriesService eventCategoriesService, IEventService eventService, IOrganiserService organiserService)
        {
            _eventCategoriesService = eventCategoriesService;
            _eventService = eventService;
            _organiserService = organiserService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventCategories>>> GetAllEventCategories()
        {
            IEnumerable<EventCategories> eventCategories = await _eventCategoriesService.GetAllEventCategoriesAsync();
            return Ok(eventCategories);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<EventCategories>> GetEventCategoryById(int id)
        {
            EventCategories? eventCategory = await _eventCategoriesService.GetEventCategoryByIdAsync(id);
            if (eventCategory == null)
            {
                return NotFound();
            }
            return Ok(eventCategory);
        }
        // Only Admins or the Organiser who owns the Event can create an EventCategory
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<EventCategories>> CreateEventCategory(EventCategories eventCategory)
        {
            string? currentUserIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole("Admin");

            if (!isAdmin)
            {
                Event? ev = await _eventService.GetEventByIdAsync(eventCategory.EventId);
                if (ev == null) return Forbid();
                Organiser? organiser = await _organiserService.GetOrganiserById(ev.OrganiserId);
                if (organiser == null) return Forbid();
                if (!this.IsAdminOrOwner(organiser.UserId)) return Forbid();
            }
            EventCategories createdEventCategory = await _eventCategoriesService.CreateEventCategoryAsync(eventCategory);
            if (createdEventCategory == null)
            {
                return BadRequest("The specified EventId or CategoryId does not exist!");
            }
            return CreatedAtAction(nameof(GetEventCategoryById), new { id = createdEventCategory.EventId }, createdEventCategory);
        }
        // Admins or owning Organiser can update
        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<EventCategories>> UpdateEventCategory(int id, EventCategories eventCategory)
        {
            EventCategories? existing = await _eventCategoriesService.GetEventCategoryByIdAsync(id);
            if (existing == null) return NotFound();
            string? currentUserIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole("Admin");

            if (!isAdmin)
            {
                Event? ev = await _eventService.GetEventByIdAsync(existing.EventId);
                if (ev == null) return Forbid();
                Organiser? organiser = await _organiserService.GetOrganiserById(ev.OrganiserId);
                if (organiser == null) return Forbid();
                if (!int.TryParse(currentUserIdClaim, out int currentUserId) || organiser.UserId != currentUserId) return Forbid();
            }

            EventCategories? updatedEventCategory = await _eventCategoriesService.UpdateEventCategoryAsync(id, eventCategory);
            if (updatedEventCategory == null)
            {
                return NotFound();
            }
            return Ok(updatedEventCategory);
        }
        // Admins or owning Organiser can delete
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteEventCategory(int id)
        {
            EventCategories? existing = await _eventCategoriesService.GetEventCategoryByIdAsync(id);
            if (existing == null) return NotFound("This EventCategory does not exist!");

            string? currentUserIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole("Admin");

            if (!isAdmin)
            {
                Event? ev = await _eventService.GetEventByIdAsync(existing.EventId);
                if (ev == null) return Forbid();
                Organiser? organiser = await _organiserService.GetOrganiserById(ev.OrganiserId);
                if (organiser == null) return Forbid();
                if (!int.TryParse(currentUserIdClaim, out int currentUserId) || organiser.UserId != currentUserId) return Forbid();
            }

            bool result = await _eventCategoriesService.DeleteEventCategoryAsync(id);
            if (!result)
            {
                return NotFound("This EventCategory does not exist!");
            }
            return StatusCode(204);
        }
    }
}
