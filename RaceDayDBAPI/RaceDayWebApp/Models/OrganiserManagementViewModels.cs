using System.ComponentModel.DataAnnotations;

namespace RaceDayWebApp.Models
{
    public class OrganiserEventsViewModel
    {
        public List<OrganiserManagedEvent> Events { get; set; } = new List<OrganiserManagedEvent>();
        public string? Message { get; set; }
    }

    public class OrganiserManagedEvent
    {
        public int EventId { get; set; }
        public int OrganiserId { get; set; }
        public string EventName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string? BannerUrl { get; set; }
    }

    public class EditEventViewModel
    {
        public int EventId { get; set; }

        [Required]
        [Display(Name = "Event name")]
        public string EventName { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Event date")]
        public DateTime EventDate { get; set; }

        [Display(Name = "Categories")]
        public List<int> CategoryIds { get; set; } = new List<int>();

        public List<OrganiserCategoryApiResponse> Categories { get; set; } = new List<OrganiserCategoryApiResponse>();
    }

    public class OrganiserCategoryApiResponse
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }

    public class OrganiserEnrolmentsViewModel
    {
        public List<OrganiserEnrolmentRow> Enrolments { get; set; } = new List<OrganiserEnrolmentRow>();
        public string? Message { get; set; }
    }

    public class OrganiserEnrolmentRow
    {
        public int EnrollmentId { get; set; }
        public int EventId { get; set; }
        public string EventName { get; set; } = string.Empty;
        public string ParticipantName { get; set; } = string.Empty;
        public int EventCategoriesId { get; set; }
        public bool HasResult { get; set; }
        public int? ResultId { get; set; }
        public int? RaceTimeInMins { get; set; }
        public int? Position { get; set; }
    }

    public class CreateResultViewModel
    {
        [Required]
        public int EnrollmentId { get; set; }

        [Range(1, int.MaxValue)]
        [Display(Name = "Race time in minutes")]
        public int RaceTimeInMins { get; set; }

        [Range(1, int.MaxValue)]
        public int Position { get; set; }
    }

    public class OrganiserResultRequest
    {
        public int EnrollmentId { get; set; }
        public int RaceTimeInMins { get; set; }
        public int Position { get; set; }
    }

    public class OrganiserParticipantApiResponse
    {
        public int ParticipantId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
    }

    public class OrganiserEnrollmentApiResponse
    {
        public int EnrollmentId { get; set; }
        public int ParticipantId { get; set; }
        public int EventCategoriesId { get; set; }
    }

    public class OrganiserEventCategoryApiResponse
    {
        public int EventCategoriesId { get; set; }
        public int EventId { get; set; }
        public int CategoryId { get; set; }
    }

    public class OrganiserResultApiResponse
    {
        public int ResultId { get; set; }
        public int EnrollmentId { get; set; }
        public int RaceTimeInMins { get; set; }
        public int Position { get; set; }
    }
}
