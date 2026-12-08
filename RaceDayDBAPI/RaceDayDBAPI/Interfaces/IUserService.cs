using RaceDayDBAPI.Models;

namespace RaceDayDBAPI.Interfaces
{
    public interface IUserService
    {
        public Task<Users> GetUserByIdAsync(int id);
        public Task<IEnumerable<Users>> ListUsersAsync();
        public Task<Users> CreateUserAsync(Users user);
        public Task<Users> UpdateUserAsync(int id, Users user);
        public Task<bool> DeleteUserAsync(int id);  
    }
}
