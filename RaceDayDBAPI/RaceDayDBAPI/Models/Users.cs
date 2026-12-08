using System.ComponentModel.DataAnnotations;

namespace RaceDayDBAPI.Models
{
    public class Users
    {
        [Key]
        public int UserId { get; set; }
        [Required]
        public string UserName { get; set; } = string.Empty;
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        [Required]
        public UserRole Role { get; set; }

        // Navigation
        public ICollection<Organiser> Organisers { get; set; }
        public ICollection<Participant> Participants { get; set; }
    }
    public enum UserRole
    {
        Admin,
        Organiser,
        Participant
    }
}
