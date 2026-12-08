using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RaceDayDBAPI.DTOs
{
    public class EventUpdateDTO
    {
        [Required]
        public string EventName { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public DateTime EventDate { get; set; }

        public List<int> CategoryIds { get; set; } = new List<int>();
    }
}
