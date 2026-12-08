using System;
using System.ComponentModel.DataAnnotations;

namespace RaceDayDBAPI.Models
{
    public class EventCategories
    {
        public int EventCategoriesId { get; set; }
        [Required]
        public int EventId { get; set; }
        [Required]
        public int CategoryId { get; set; }
        [Required]
        public DateTime DateOfCreation { get; set; }

        // Navigation
        public Event Event { get; set; }
        public Category Category { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; }
    }
}
