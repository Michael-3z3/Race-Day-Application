using System;
using System.ComponentModel.DataAnnotations;

namespace RaceDayDBAPI.Models
{
    public class Enrollment
    {
        public int EnrollmentId { get; set; }
        [Required]
        public int ParticipantId { get; set; }
        [Required]
        public int EventCategoriesId { get; set; }
        [Required]
        public DateTime EnrollmentDate { get; set; }

        // Navigation
        public Participant Participant { get; set; }
        public EventCategories EventCategories { get; set; }
        public Result Result { get; set; }
    }
}
