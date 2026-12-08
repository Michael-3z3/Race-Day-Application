using System.ComponentModel.DataAnnotations;

namespace RaceDayDBAPI.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }
        [Required]
        public string CategoryName { get; set; } = string.Empty;
        [Required]
        public TransportType TransportType { get; set; }

        // Navigation
        public ICollection<EventCategories> EventCategories { get; set; }
    }

    public enum TransportType
    {
        BikeRace, CarRace, FootRace, Walking,Swimming, Mixed
    }
}
