namespace RaceDayWebApp.Models
{
    public class ParticipantEventsViewModel
    {
        public List<ParticipantAvailableEvent> Events { get; set; } = new List<ParticipantAvailableEvent>();
        public string? Message { get; set; }
    }

    public class ParticipantAvailableEvent
    {
        public int EventId { get; set; }
        public string EventName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string? BannerUrl { get; set; }
        public List<ParticipantEventCategoryOption> Categories { get; set; } = new List<ParticipantEventCategoryOption>();
    }

    public class ParticipantEventCategoryOption
    {
        public int EventCategoriesId { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public bool IsEnrolled { get; set; }
    }

    public class ParticipantEnrollmentRequest
    {
        public int ParticipantId { get; set; }
        public int EventCategoriesId { get; set; }
        public DateTime EnrollmentDate { get; set; }
    }

    public class ParticipantCategoryApiResponse
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }

    public class ParticipantEventCategoryApiResponse
    {
        public int EventCategoriesId { get; set; }
        public int EventId { get; set; }
        public int CategoryId { get; set; }
    }
}
