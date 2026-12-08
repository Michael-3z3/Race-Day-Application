using System;
using System.ComponentModel.DataAnnotations;

namespace RaceDayDBAPI.Models
{
    public class Booking
    {
        public int BookingId { get; set; }
        [Required]
        public int EventId { get; set; }
        [Required]
        public int LocationId { get; set; }
        [Required]
        public DateTime BookingDate { get; set; }

        // Navigation
        public Event Event { get; set; }
        public Location Location { get; set; }
    }
}
