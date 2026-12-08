using Microsoft.AspNetCore.Mvc;
using RaceDayDBAPI.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using RaceDayDBAPI.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using RaceDayDBAPI.DTOs;


namespace RaceDayDBAPI.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        private readonly RaceDayDbContext _context;
        
        public AuthController(RaceDayDbContext context)
        {
            _context = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(UserDTO userDto)
        {

            if(userDto.Role == UserRole.Admin)
            {
                return BadRequest("Cannot register as Admin");
            }

            PasswordHasher<Users> passwordHasher = new PasswordHasher<Users>();
            try
            {
                Users newUser = new Users
                {
                    UserName = userDto.UserName,
                    Role = userDto.Role
                };

                //Updating the PasswordHash property with the hashed password
                newUser.PasswordHash = passwordHasher.HashPassword(newUser, userDto.Password);

                _context.Users.Add(newUser);
                await _context.SaveChangesAsync();

                if (newUser.Role == UserRole.Organiser)
                {
                    Organiser organiserProfile = new Organiser
                    {
                        UserId = newUser.UserId,
                        FirstName = string.Empty,
                        Surname = string.Empty,
                        PhoneNumber = string.Empty,
                        CompanyName = string.Empty,
                        Email = string.Empty
                    };

                    _context.Organisers.Add(organiserProfile);
                    await _context.SaveChangesAsync();
                }
                else if (newUser.Role == UserRole.Participant)
                {
                    Participant participantProfile = new Participant
                    {
                        UserId = newUser.UserId,
                        FirstName = newUser.UserName,
                        Surname = string.Empty,
                        PhoneNumber = string.Empty,
                        Email = string.Empty,
                        Gender = Gender.M
                    };

                    _context.Participants.Add(participantProfile);
                    await _context.SaveChangesAsync();
                }

                return Ok("User registered successfully");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error creating user: {ex.Message}");
            }
            
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] DTOs.LoginDTO login)
        {
            PasswordHasher<Users> passwordHasher = new PasswordHasher<Users>();
            Users? user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == login.Username);
            if (user == null)
            {
                return Unauthorized("Invalid username or password");
            }
            PasswordVerificationResult result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, login.Password);
            if (result != PasswordVerificationResult.Success)
            {
                return Unauthorized("Invalid username or password");
            }

            if (user.Role == UserRole.Organiser &&
                !await _context.Organisers.AnyAsync(organiser => organiser.UserId == user.UserId))
            {
                Organiser organiserProfile = new Organiser
                {
                    UserId = user.UserId,
                    FirstName = string.Empty,
                    Surname = string.Empty,
                    PhoneNumber = string.Empty,
                    CompanyName = string.Empty,
                    Email = string.Empty
                };

                _context.Organisers.Add(organiserProfile);
                await _context.SaveChangesAsync();
            }
            else if (user.Role == UserRole.Participant &&
                !await _context.Participants.AnyAsync(participant => participant.UserId == user.UserId))
            {
                Participant participantProfile = new Participant
                {
                    UserId = user.UserId,
                    FirstName = user.UserName,
                    Surname = string.Empty,
                    PhoneNumber = string.Empty,
                    Email = string.Empty,
                    Gender = Gender.M
                };

                _context.Participants.Add(participantProfile);
                await _context.SaveChangesAsync();
            }

            // Create claims and sign in the user
            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims, "SharedCookie");

            ClaimsPrincipal claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            await HttpContext.SignInAsync("SharedCookie", claimsPrincipal);
            return Ok(new
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Role = user.Role
            });
        }

        [HttpGet("denied")]
        public IActionResult Denied()
        {
            return Forbid("You do not have permission to access this resource.");
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("SharedCookie");
            return Ok("Logged out");
        }
    }
}
