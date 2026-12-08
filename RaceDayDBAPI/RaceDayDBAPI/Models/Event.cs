using System;
using System.ComponentModel.DataAnnotations;

namespace RaceDayDBAPI.Models
{
    public class Event
    {
        public int EventId { get; set; }
        [Required]
        public int OrganiserId { get; set; }
        [Required]
        public string EventName { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; } = string.Empty;
        [Required]
        public DateTime EventDate { get; set; }

        // I store the banner URL here. Azure upload will be added in the next step.
        public string? BannerUrl { get; set; }

        // Navigation properties that will allow me to join tables below:
        public Organiser Organiser { get; set; }
        public ICollection<EventCategories> EventCategories { get; set; }
        public ICollection<Booking> Bookings { get; set; }
    }
}
