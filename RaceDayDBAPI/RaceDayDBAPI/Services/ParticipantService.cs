using RaceDayDBAPI.Data;
using RaceDayDBAPI.Interfaces;
using RaceDayDBAPI.Models;
using Microsoft.EntityFrameworkCore;
using RaceDayDBAPI.DTOs;

namespace RaceDayDBAPI.Services
{
    public class ParticipantService : IParticipantService
    {
        private readonly RaceDayDbContext _context;
        public ParticipantService(RaceDayDbContext context)
        {
            _context = context;
        }
        public async Task<List<Participant>> GetAllParticipants()
        {
            return await _context.Participants.ToListAsync();
        }
        public async Task<Participant> GetParticipantById(int id)
        {
            return await _context.Participants.FindAsync(id);
        }
        public async Task<Participant> AddParticipant(DummyParticipant participant)
        {
            if (!Enum.IsDefined(typeof(Gender), participant.Gender))
            {
                return null;
            }
            Participant p = new Participant
            {
                UserId = participant.UserId,
                FirstName = participant.FirstName,
                Surname = participant.Surname,
                PhoneNumber = participant.PhoneNumber,
                Email = participant.Email,
                Gender = participant.Gender
            };
            _context.Participants.Add(p);
            await _context.SaveChangesAsync();
            return p;
        }
        public async Task<Participant> UpdateParticipant(int id, DummyParticipant participant)
        {
            Participant existingParticipant = await _context.Participants.FindAsync(id);
            if (existingParticipant == null)
            {
                return null;
            }
            existingParticipant.FirstName = participant.FirstName;
            existingParticipant.Surname = participant.Surname;
            existingParticipant.Email = participant.Email;
            existingParticipant.PhoneNumber = participant.PhoneNumber;
            await _context.SaveChangesAsync();
            return existingParticipant;
        }

        public async Task<Participant?> UpdateProfilePictureUrl(int id, string profilePictureUrl)
        {
            Participant? existingParticipant = await _context.Participants.FindAsync(id);
            if (existingParticipant == null)
            {
                return null;
            }

            existingParticipant.ProfilePictureUrl = profilePictureUrl;
            await _context.SaveChangesAsync();
            return existingParticipant;
        }
        public async Task<bool> DeleteParticipant(int id)
        {
            var participant = await _context.Participants.FindAsync(id);
            if (participant == null)
            {
                return false;
            }
            _context.Participants.Remove(participant);
            await _context.SaveChangesAsync();
            return true;
        }
    }
    
}
