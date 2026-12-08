using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using RaceDayDBAPI.DTOs;
using RaceDayDBAPI.Interfaces;
using RaceDayDBAPI.Models;

namespace RaceDayDBAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParticipantController : ControllerBase
    {
        private readonly IParticipantService _participantService;
        private readonly IProfilePictureService _profilePictureService;

        public ParticipantController(
            IParticipantService participantService,
            IProfilePictureService profilePictureService)
        {
            _participantService = participantService;
            _profilePictureService = profilePictureService;
        }
        [HttpGet]
        public async Task<ActionResult<List<Participant>>> GetAllParticipants()
        {
            List<Participant> participants = await _participantService.GetAllParticipants();
            return Ok(participants);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Participant>> GetParticipantById(int id)
        {
            var participant = await _participantService.GetParticipantById(id);
            if (participant == null)
            {
                return NotFound();
            }
            return Ok(participant);
        }

        [AllowAnonymous]
        [HttpGet("{id}/profile-picture")]
        public async Task<IActionResult> GetProfilePicture(int id)
        {
            Participant? participant = await _participantService.GetParticipantById(id);
            if (participant == null || string.IsNullOrWhiteSpace(participant.ProfilePictureUrl))
            {
                return NotFound();
            }

            string blobName = Uri.UnescapeDataString(
                participant.ProfilePictureUrl.Split("blobName=", StringSplitOptions.None).Last());
            BlobDownloadResult? picture =
                await _profilePictureService.DownloadProfilePictureAsync(blobName);

            if (picture == null)
            {
                return NotFound();
            }

            string contentType = picture.Details.ContentType ?? "application/octet-stream";
            return File(picture.Content.ToArray(), contentType);
        }

        [Authorize(Roles = "Participant,Admin")]
        [HttpPost("{id}/profile-picture")]
        public async Task<ActionResult<Participant>> UploadProfilePicture(
            int id,
            [FromForm] ProfilePictureUploadRequest uploadRequest)
        {
            Participant? participant = await _participantService.GetParticipantById(id);
            if (participant == null)
            {
                return NotFound();
            }

            string? userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole("Admin");
            if (!isAdmin || string.IsNullOrWhiteSpace(userIdClaim))
            {
                if (!int.TryParse(userIdClaim, out int currentUserId) ||
                    participant.UserId != currentUserId)
                {
                    return Forbid();
                }
            }

            IFormFile? picture = uploadRequest.Picture;
            if (picture == null || picture.Length == 0)
            {
                return BadRequest("Please select a profile picture.");
            }

            long maximumFileSize = 5 * 1024 * 1024;
            string[] allowedContentTypes = { "image/jpeg", "image/png", "image/webp" };
            if (picture.Length > maximumFileSize ||
                !allowedContentTypes.Contains(picture.ContentType.ToLowerInvariant()))
            {
                return BadRequest("The profile picture must be JPG, PNG, or WEBP and smaller than 5 MB.");
            }

            string? oldPictureUrl = participant.ProfilePictureUrl;
            string blobName = await _profilePictureService.UploadProfilePictureAsync(id, picture);
            string profilePictureUrl = $"/api/Participant/{id}/profile-picture?blobName={Uri.EscapeDataString(blobName)}";

            Participant? updatedParticipant = await _participantService.UpdateProfilePictureUrl(
                id,
                profilePictureUrl);

            if (updatedParticipant == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrWhiteSpace(oldPictureUrl))
            {
                string oldBlobName = Uri.UnescapeDataString(
                    oldPictureUrl.Split("blobName=", StringSplitOptions.None).Last());
                await _profilePictureService.DeleteProfilePictureAsync(oldBlobName);
            }

            return Ok(updatedParticipant);
        }
        // Participants can create their own participant profile, Admins can also create
        [Authorize(Roles = "Admin,Participant")]
        [HttpPost]
        public async Task<ActionResult<Participant>> AddParticipant(DummyParticipant participant)
        {
            string? currentUserIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole("Admin");

            // If not admin, ensure the user is creating a Participant linked to their own UserId
            if (!isAdmin)
            {
                if (!int.TryParse(currentUserIdClaim, out int currentUserId)) return Forbid();
                // Force the participant.UserId to the current user id to avoid trusting client input
                participant.UserId = currentUserId;
            }
            Participant? newParticipant = await _participantService.AddParticipant(participant);
            if (newParticipant == null)
            {
                return BadRequest("Invalid parameters.");
            }
            return CreatedAtAction(nameof(GetParticipantById), new { id = newParticipant.ParticipantId }, newParticipant);
        }
        // Admins or the participant themselves can update
        [Authorize]
        [HttpPut("{id}")]
        public async Task<ActionResult<Participant>> UpdateParticipant(int id, DummyParticipant participant)
        {
            string? currentUserIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole("Admin");

            if (!isAdmin)
            {
                Participant? existing = await _participantService.GetParticipantById(id);
                if (existing == null) return NotFound();
                if (!int.TryParse(currentUserIdClaim, out int currentUserId) || existing.UserId != currentUserId) return Forbid();
            }

            Participant? updatedParticipant = await _participantService.UpdateParticipant(id, participant);
            if (updatedParticipant == null)
            {
                return NotFound();
            }
            return Ok(updatedParticipant);
        }
        // Admins or the participant themselves can delete
        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteParticipant(int id)
        {
            string? currentUserIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isAdmin = User.IsInRole("Admin");

            Participant? existing = await _participantService.GetParticipantById(id);
            if (existing == null) return NotFound("Participant not found");

            if (!isAdmin)
            {
                if (!int.TryParse(currentUserIdClaim, out int currentUserId) || existing.UserId != currentUserId)
                {
                    return Forbid();
                }
            }

            bool result = await _participantService.DeleteParticipant(id);
            if (!result)
            {
                return NotFound("Participant not found");
            }
            return StatusCode(204);
        }
    }
}
