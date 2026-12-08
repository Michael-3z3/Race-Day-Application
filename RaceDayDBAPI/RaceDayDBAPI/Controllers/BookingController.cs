using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using RaceDayDBAPI.Interfaces;
using RaceDayDBAPI.Helpers;
using RaceDayDBAPI.Models;

namespace RaceDayDBAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly IEventService _eventService;
        private readonly IOrganiserService _organiserService;

        public BookingController(IBookingService bookingService, IEventService eventService, IOrganiserService organiserService)
        {
            _bookingService = bookingService;
            _eventService = eventService;
            _organiserService = organiserService;
        }
        // Listing all bookings is admin-only
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAllBookings()
        {
            IEnumerable<Booking> bookings = await _bookingService.GetAllBookingsAsync();
            return Ok(bookings);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookingById(int id)
        {
            Booking? booking = await _bookingService.GetBookingByIdAsync(id);
            if (booking == null)
            {
                return NotFound();
            }
            return Ok(booking);
        }
        // Creating bookings: Admins or Organisers for their events
        [Authorize(Roles = "Admin,Organiser")]
        [HttpPost]
        public async Task<IActionResult> CreateBooking([FromBody] Booking newBooking)
        {
            string? currentUserIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole("Admin");

            if (!isAdmin)
            {
                Event? ev = await _eventService.GetEventByIdAsync(newBooking.EventId);
                if (ev == null) return Forbid();
                Organiser? organiser = await _organiserService.GetOrganiserById(ev.OrganiserId);
                if (organiser == null) return Forbid();
                if (!this.IsAdminOrOwner(organiser.UserId)) return Forbid();
            }

            Booking? booking = await _bookingService.CreateBookingAsync(newBooking);
            if (booking == null)
            {
                return BadRequest("Invalid EventId or LocationId or database update exception!");
            }
            return CreatedAtAction(nameof(GetBookingById), new { id = booking.BookingId }, booking);
        }

        // Admins or organisers who own the event can update
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBooking(int id, [FromBody] Booking updatedBooking)
        {
            Booking? existing = await _bookingService.GetBookingByIdAsync(id);
            if (existing == null) return NotFound();

            string? currentUserIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole("Admin");

            if (!isAdmin)
            {
                Event? ev = await _eventService.GetEventByIdAsync(existing.EventId);
                if (ev == null) return Forbid();
                Organiser? organiser = await _organiserService.GetOrganiserById(ev.OrganiserId);
                if (organiser == null) return Forbid();
                if (!this.IsAdminOrOwner(organiser.UserId)) return Forbid();
            }

            Booking? booking = await _bookingService.UpdateBookingAsync(id, updatedBooking);
            if (booking == null)
            {
                return NotFound("The BookingId was either not Found, or there was an error updating the booking. " +
                    "Make sure the IDs for both the booking and the associated entities are correct.");
            }
            return Ok(booking);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            Booking? existing = await _bookingService.GetBookingByIdAsync(id);
            if (existing == null) return NotFound();

            string? currentUserIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole("Admin");

            if (!isAdmin)
            {
                Event? ev = await _eventService.GetEventByIdAsync(existing.EventId);
                if (ev == null) return Forbid();
                Organiser? organiser = await _organiserService.GetOrganiserById(ev.OrganiserId);
                if (organiser == null) return Forbid();
                if (!this.IsAdminOrOwner(organiser.UserId)) return Forbid();
            }

            bool result = await _bookingService.DeleteBookingAsync(id);
            if (!result)
            {
                return NotFound("The BookingId was not found.");
            }
            return StatusCode(204); // No Content
        }
    }
}
