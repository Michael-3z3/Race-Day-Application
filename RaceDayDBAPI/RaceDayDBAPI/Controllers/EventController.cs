using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RaceDayDBAPI.Helpers;
using RaceDayDBAPI.Interfaces;
using RaceDayDBAPI.Models;
using RaceDayDBAPI.DTOs;

namespace RaceDayDBAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventController : ControllerBase
    {
        private readonly IEventService _eventService;
        private readonly IOrganiserService _organiserService;
        private readonly IEventBannerService? _eventBannerService;

        public EventController(
            IEventService eventService,
            IOrganiserService organiserService,
            IEventBannerService? eventBannerService = null)
        {
            _eventService = eventService;
            _organiserService = organiserService;
            _eventBannerService = eventBannerService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Event>>> GetAllEvents()
        {
            IEnumerable<Event> events = await _eventService.GetAllEventsAsync();
            return Ok(events);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Event>> GetEventById(int id)
        {
            Event? currentEvent = await _eventService.GetEventByIdAsync(id);
            if (currentEvent == null)
            {
                return NotFound();
            }

            return Ok(currentEvent);
        }

        [HttpGet("{id}/banner")]
        public async Task<IActionResult> GetEventBanner(int id)
        {
            Event? currentEvent = await _eventService.GetEventByIdAsync(id);
            if (currentEvent == null || string.IsNullOrWhiteSpace(currentEvent.BannerUrl))
            {
                return NotFound();
            }

            if (_eventBannerService == null)
            {
                return NotFound();
            }

            string blobName = Uri.UnescapeDataString(
                currentEvent.BannerUrl.Split("blobName=", StringSplitOptions.None).Last());
            BlobDownloadResult? banner =
                await _eventBannerService.DownloadBannerAsync(blobName);

            if (banner == null)
            {
                return NotFound();
            }

            string contentType = banner.Details.ContentType ?? "application/octet-stream";
            return File(banner.Content.ToArray(), contentType);
        }

        [Authorize(Roles = "Admin,Organiser")]
        [HttpPost("{id}/banner")]
        public async Task<IActionResult> UploadEventBanner(
            int id,
            [FromForm] EventBannerUploadRequest uploadRequest)
        {
            Event? currentEvent = await _eventService.GetEventByIdAsync(id);
            if (currentEvent == null)
            {
                return NotFound();
            }

            Organiser? organiser = await _organiserService.GetOrganiserById(currentEvent.OrganiserId);
            if (organiser == null || !this.IsAdminOrOwner(organiser.UserId))
            {
                return Forbid();
            }

            IFormFile? bannerImage = uploadRequest.BannerImage;
            if (bannerImage == null || bannerImage.Length == 0)
            {
                return BadRequest("Please select a banner image.");
            }

            long maximumFileSize = 5 * 1024 * 1024;
            string[] allowedContentTypes = { "image/jpeg", "image/png", "image/webp" };
            if (bannerImage.Length > maximumFileSize ||
                !allowedContentTypes.Contains(bannerImage.ContentType.ToLowerInvariant()))
            {
                return BadRequest("The banner must be a JPG, JPEG, or WEBP image smaller than 5 MB.");
            }

            string? oldBannerUrl = currentEvent.BannerUrl;
            string blobName = await _eventBannerService.UploadBannerAsync(id, bannerImage);
            string bannerUrl = $"/api/Event/{id}/banner?blobName={Uri.EscapeDataString(blobName)}";

            Event? updatedEvent = await _eventService.UpdateBannerUrlAsync(id, bannerUrl);
            if (updatedEvent == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrWhiteSpace(oldBannerUrl))
            {
                string oldBlobName = Uri.UnescapeDataString(
                    oldBannerUrl.Split("blobName=", StringSplitOptions.None).Last());
                await _eventBannerService.DeleteBannerAsync(oldBlobName);
            }

            return Ok(new
            {
                updatedEvent.EventId,
                updatedEvent.OrganiserId,
                updatedEvent.EventName,
                updatedEvent.Description,
                updatedEvent.EventDate,
                updatedEvent.BannerUrl
            });
        }

        [Authorize(Roles = "Admin,Organiser")]
        [HttpPost]
        public async Task<ActionResult<Event>> CreateEvent(EventCreateDTO eventDetails)
        {
            // I validate the basic event fields before sending the event to the service.
            if (eventDetails == null ||
                string.IsNullOrWhiteSpace(eventDetails.EventName) ||
                string.IsNullOrWhiteSpace(eventDetails.Description))
            {
                return BadRequest("Invalid input for the Event Attributes");
            }

            Event newEvent = new Event
            {
                OrganiserId = eventDetails.OrganiserId,
                EventName = eventDetails.EventName,
                Description = eventDetails.Description,
                EventDate = eventDetails.EventDate
            };

            Event? currentEvent = await _eventService.CreateEventAsync(newEvent);
            if (currentEvent == null)
            {
                return BadRequest("The organiser could not be found.");
            }

            return CreatedAtAction(nameof(GetEventById), new { id = currentEvent.EventId }, currentEvent);
        }

        // I allow admins to update any event, but organisers can update only their own events.
        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<Event>> UpdateEvent(int id, EventUpdateDTO eventDetails)
        {
            Event? existingEvent = await _eventService.GetEventByIdAsync(id);
            if (existingEvent == null)
            {
                return NotFound();
            }

            Organiser? organiser = await _organiserService.GetOrganiserById(existingEvent.OrganiserId);
            if (organiser == null || !this.IsAdminOrOwner(organiser.UserId))
            {
                return Forbid();
            }

            Event eventUpdate = new Event
            {
                OrganiserId = existingEvent.OrganiserId,
                EventName = eventDetails.EventName,
                Description = eventDetails.Description,
                EventDate = eventDetails.EventDate,
                BannerUrl = existingEvent.BannerUrl
            };

            Event? updatedEvent;
            try
            {
                updatedEvent = await _eventService.UpdateEventAsync(
                    id,
                    eventUpdate,
                    eventDetails.CategoryIds);
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(exception.Message);
            }
            if (updatedEvent == null)
            {
                return NotFound();
            }

            return Ok(updatedEvent);
        }

        // I allow admins to delete any event, but organisers can delete only their own events.
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteEvent(int id)
        {
            Event? currentEvent = await _eventService.GetEventByIdAsync(id);
            if (currentEvent == null)
            {
                return NotFound();
            }

            Organiser? organiser = await _organiserService.GetOrganiserById(currentEvent.OrganiserId);
            if (organiser == null || !this.IsAdminOrOwner(organiser.UserId))
            {
                return Forbid();
            }

            bool deleted = await _eventService.DeleteEventAsync(id);
            if (!deleted)
            {
                return NotFound();
            }

            if (!string.IsNullOrWhiteSpace(currentEvent.BannerUrl))
            {
                string oldBlobName = Uri.UnescapeDataString(
                    currentEvent.BannerUrl.Split("blobName=", StringSplitOptions.None).Last());
                await _eventBannerService.DeleteBannerAsync(oldBlobName);
            }

            return Ok(true);
        }
    }
}