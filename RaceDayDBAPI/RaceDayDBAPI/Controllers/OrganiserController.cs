using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using RaceDayDBAPI.Helpers;
using RaceDayDBAPI.DTOs;
using RaceDayDBAPI.Interfaces;
using RaceDayDBAPI.Models;

namespace RaceDayDBAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrganiserController : ControllerBase
    {
        private readonly IOrganiserService _organiserService;

        public OrganiserController(IOrganiserService organiserService)
        {
            _organiserService = organiserService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrganisers()
        {
            List<Organiser> organisers = await _organiserService.GetAllOrganisers();
            return Ok(organisers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrganiserById(int id)
        {
            Organiser? organiser = await _organiserService.GetOrganiserById(id);
            if (organiser == null)
            {
                return NotFound();
            }
            return Ok(organiser);
        }

        // Only Admins can add organisers
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddOrganiser([FromBody] DummyOrganiser organiser)
        {
            Organiser addedOrganiser = await _organiserService.AddOrganiser(organiser);
            return CreatedAtAction(nameof(GetOrganiserById), new { id = addedOrganiser.OrganiserId }, addedOrganiser);
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrganiser(int id, [FromBody] DummyOrganiser organiser)
        {
            string? currentUserIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole("Admin");

            if (!isAdmin)
            {
                Organiser? existing = await _organiserService.GetOrganiserById(id);
                if (existing == null) return NotFound();
                if (!this.IsAdminOrOwner(existing.UserId)) return Forbid();
            }

            Organiser? updatedOrganiser = await _organiserService.UpdateOrganiser(id, organiser);
            if (updatedOrganiser == null)
            {
                return NotFound();
            }
            return Ok(updatedOrganiser);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrganiser(int id)
        {
            bool deleted = await _organiserService.DeleteOrganiser(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
