using RaceDayDBAPI.Models;
using System.ComponentModel.DataAnnotations;

namespace RaceDayDBAPI.DTOs
{
    public class DummyParticipant
    {
        // When creating a Participant, clients may provide UserId. Non-admin requests will be validated server-side.
        public int UserId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public Gender Gender { get; set; }
    }
}
