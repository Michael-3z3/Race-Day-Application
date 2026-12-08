using System.ComponentModel.DataAnnotations;

namespace RaceDayDBAPI.Models
{
    public class Participant
    {
        [Key]
        public int ParticipantId { get; set; }
        [Required]
        public int UserId { get; set; }
        [Required]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        public string Surname { get; set; } = string.Empty;
        [Required]
        public string PhoneNumber { get; set; } = string.Empty;
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required]
        public Gender Gender { get; set; }
        public string? ProfilePictureUrl { get; set; }

        // Navigation
        public Users User { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; }
    }
    public enum Gender
    {
        M,F
    }
}
