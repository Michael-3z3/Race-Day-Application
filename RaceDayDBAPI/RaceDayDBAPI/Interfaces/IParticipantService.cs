using RaceDayDBAPI.DTOs;
using RaceDayDBAPI.Models;

namespace RaceDayDBAPI.Interfaces
{
    public interface IParticipantService
    {
        public Task<List<Participant>> GetAllParticipants();
        public Task<Participant> GetParticipantById(int id);
        public Task<Participant> AddParticipant(DummyParticipant participant);
        public Task<Participant> UpdateParticipant(int id, DummyParticipant participant);
        public Task<Participant?> UpdateProfilePictureUrl(int id, string profilePictureUrl);
        public Task<bool> DeleteParticipant(int id);
    }
}
