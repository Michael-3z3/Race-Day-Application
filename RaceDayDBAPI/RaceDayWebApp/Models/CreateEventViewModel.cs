using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace RaceDayWebApp.Models
{
    public class CreateEventViewModel
    {
        [Required]
        [Display(Name = "Event name")]
        public string EventName { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Event date")]
        public DateTime EventDate { get; set; } = DateTime.Now.AddDays(1);

        [Display(Name = "Banner image")]
        public IFormFile? BannerImage { get; set; }
    }
}
