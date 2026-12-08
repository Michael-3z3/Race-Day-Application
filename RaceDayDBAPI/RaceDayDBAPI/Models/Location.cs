using System.ComponentModel.DataAnnotations;

namespace RaceDayDBAPI.Models
{
    public class Location
    {
        public int LocationId { get; set; }
        [Required]
        public string MeetingPoint { get; set; } = string.Empty;
        [Required]
        public string StartingPoint { get; set; } = string.Empty;
        [Required]
        public string EndingPoint { get; set; } = string.Empty;
        [Required]
        public int TotalDistanceInKm { get; set; }
        [Required]
        public int MaxParticipants { get; set; }

        // Navigation
        public ICollection<Booking> Bookings { get; set; }
    }
}
