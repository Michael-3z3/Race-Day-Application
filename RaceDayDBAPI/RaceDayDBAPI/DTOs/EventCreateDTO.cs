using System;
using System.ComponentModel.DataAnnotations;

namespace RaceDayDBAPI.DTOs
{
    public class EventCreateDTO
    {
        [Required]
        public int OrganiserId { get; set; }

        [Required]
        public string EventName { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime EventDate { get; set; }
    }
}
