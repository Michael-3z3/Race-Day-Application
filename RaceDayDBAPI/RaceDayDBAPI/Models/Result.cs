using System.ComponentModel.DataAnnotations;

namespace RaceDayDBAPI.Models
{
    public class Result
    {
        [Key]
        public int ResultId { get; set; }
        [Required]
        public int EnrollmentId { get; set; }
        [Required]
        public int RaceTimeInMins { get; set; }
        [Required]
        public int Position { get; set; }

        // Navigation
        public Enrollment Enrollment { get; set; }
    }
}
