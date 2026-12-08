using System.ComponentModel.DataAnnotations;

namespace RaceDayDBAPI.Models
{
    public class Organiser
    {
        [Key]
        public int OrganiserId { get; set; }

        [Required]
        public int UserId { get; set; }
        [Required]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        public string Surname { get; set; } = string.Empty;
        [Required]
        public string PhoneNumber { get; set; } = string.Empty;
        [Required]
        public string CompanyName { get; set; } = string.Empty;
        [Required]
        public string Email { get; set; } = string.Empty;

        // Navigation
        public Users User { get; set; }
        public ICollection<Event> Events { get; set; }
    }
}
