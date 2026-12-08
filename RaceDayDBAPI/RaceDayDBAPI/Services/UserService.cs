using RaceDayDBAPI.Data;
using RaceDayDBAPI.Interfaces;
using RaceDayDBAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace RaceDayDBAPI.Services
{
    public class UserService : IUserService
    {
        private readonly RaceDayDbContext _context;

        public UserService(RaceDayDbContext context)
        {
            _context = context;
        }

        public async Task<Users> GetUserByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<IEnumerable<Users>> ListUsersAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<Users> CreateUserAsync(Users user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<Users> UpdateUserAsync(int id, Users user)
        {
            PasswordHasher<Users> passwordHasher = new PasswordHasher<Users>();
            Users ?existingUser = await _context.Users.FindAsync(id);

            if (existingUser == null) return null;// User not found

            Users previousUser = new Users
            {
                UserId = existingUser.UserId,
                UserName = existingUser.UserName,
                PasswordHash = existingUser.PasswordHash,
                Role = existingUser.Role
            };
            if(user.Role != previousUser.Role)
            {
                return null; // Role change is not allowed
            }
            
            existingUser.UserName = user.UserName;
            existingUser.PasswordHash = passwordHasher.HashPassword(existingUser, user.PasswordHash);
            
            await _context.SaveChangesAsync();
            return existingUser;
        }

        [Authorize(Roles = "Admin")]
        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
