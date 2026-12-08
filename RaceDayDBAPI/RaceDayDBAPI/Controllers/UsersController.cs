using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RaceDayDBAPI.Helpers;
using RaceDayDBAPI.Interfaces;
using RaceDayDBAPI.Models;
using System.Security.Claims;

namespace RaceDayDBAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        // Allow Admins to fetch any user. Allow an authenticated user to fetch their own profile.
        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            // Allow admins or the user themself
            if (!this.IsAdminOrOwner(id)) return Forbid();

            Users user = await _userService.GetUserByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        // Listing all users is an admin-only operation
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> ListUsers()
        {
            IEnumerable<Users> users = await _userService.ListUsersAsync();
            return Ok(users);
        }

        // Creating users is admin-only (per requirements)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] Users user)
        {
            Users createdUser = await _userService.CreateUserAsync(user);
            return CreatedAtAction(nameof(GetUserById), new { id = createdUser.UserId }, createdUser);
        }

        // Allow Admins to update any user. Allow an authenticated user to update their own profile.
        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] Users user)
        {
            // Allow admins or the user themself
            if (!this.IsAdminOrOwner(id)) return Forbid();

            Users updatedUser = await _userService.UpdateUserAsync(id, user);
            if (updatedUser == null) return NotFound();
            return Ok(updatedUser);
        }

        // Deleting users is admin-only
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            bool result = await _userService.DeleteUserAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        
    }
}
