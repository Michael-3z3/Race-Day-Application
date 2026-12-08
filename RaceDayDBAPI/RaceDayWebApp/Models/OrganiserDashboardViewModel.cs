namespace RaceDayWebApp.Models
{
    // I use this model to send the dashboard information to the view.
    public class OrganiserDashboardViewModel
    {
        public string OrganiserName { get; set; } = string.Empty;
        public int TotalEvents { get; set; }
        public int TotalEnrolments { get; set; }
        public int UpcomingEvents { get; set; }
        public int PublishedResults { get; set; }
        // I keep the organiser's events in a list so the view can display them.
        public List<OrganiserDashboardEvent> Events { get; set; } = new List<OrganiserDashboardEvent>();
    }

    // I use this model for one event row on the dashboard.
    public class OrganiserDashboardEvent
    {
        public int EventId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string? BannerUrl { get; set; }
        public int Enrolments { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    // I use small response models so the web app reads only the API fields it needs.
    public class DashboardEventResponse
    {
        public int EventId { get; set; }
        public int OrganiserId { get; set; }
        public string EventName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string? BannerUrl { get; set; }
    }

    public class DashboardEventCategoryResponse
    {
        public int EventCategoriesId { get; set; }
        public int EventId { get; set; }
    }

    public class DashboardEnrollmentResponse
    {
        public int EnrollmentId { get; set; }
        public int EventCategoriesId { get; set; }
    }

    public class DashboardResultResponse
    {
        public int ResultId { get; set; }
        public int EnrollmentId { get; set; }
    }
}
