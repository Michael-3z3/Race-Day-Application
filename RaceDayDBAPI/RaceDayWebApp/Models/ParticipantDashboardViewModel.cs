namespace RaceDayWebApp.Models
{
    // I use this model to send participant dashboard data to the view.
    public class ParticipantDashboardViewModel
    {
        public ParticipantProfileDisplay Profile { get; set; } = new ParticipantProfileDisplay();
        public int TotalEnrolments { get; set; }
        public int CompletedEvents { get; set; }
        public List<ParticipantEnrolmentDisplay> Enrolments { get; set; } = new List<ParticipantEnrolmentDisplay>();
        public List<ParticipantResultDisplay> Results { get; set; } = new List<ParticipantResultDisplay>();
    }

    // I use this model for the participant's personal information.
    public class ParticipantProfileDisplay
    {
        public int ParticipantId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
    }

    // I use this model for one event in the participant's enrolment list.
    public class ParticipantEnrolmentDisplay
    {
        public int EnrollmentId { get; set; }
        public string EventName { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string? BannerUrl { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    // I use this model for one result in the participant's race history.
    public class ParticipantResultDisplay
    {
        public string EventName { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string? BannerUrl { get; set; }
        public int RaceTimeInMins { get; set; }
        public int Position { get; set; }
    }

    // I use these small models to read only the fields needed from the API.
    public class ParticipantApiResponse
    {
        public int ParticipantId { get; set; }
        public int UserId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string? ProfilePictureUrl { get; set; }
    }

    public class ParticipantEventResponse
    {
        public int EventId { get; set; }
        public string EventName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string? BannerUrl { get; set; }
    }

    public class ParticipantEventCategoryResponse
    {
        public int EventCategoriesId { get; set; }
        public int EventId { get; set; }
    }

    public class ParticipantEnrollmentResponse
    {
        public int EnrollmentId { get; set; }
        public int ParticipantId { get; set; }
        public int EventCategoriesId { get; set; }
    }

    public class ParticipantResultResponse
    {
        public int EnrollmentId { get; set; }
        public int RaceTimeInMins { get; set; }
        public int Position { get; set; }
    }
}
