using RaceDayDBAPI.Models;

namespace RaceDayDBAPI.DTOs
{
    public class UserDTO
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public UserRole Role { get; set; }
    }
}
