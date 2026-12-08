using RaceDayDBAPI.Data;
using RaceDayDBAPI.Interfaces;
using RaceDayDBAPI.Models;
using Microsoft.EntityFrameworkCore;
using RaceDayDBAPI.DTOs;

namespace RaceDayDBAPI.Services
{
    public class OrganiserService : IOrganiserService
    {
        private readonly RaceDayDbContext _context;
        public OrganiserService(RaceDayDbContext context)
        {
            _context = context;
        }
        public async Task<List<Organiser>> GetAllOrganisers()
        {
            return await _context.Organisers.ToListAsync();
        }
        public async Task<Organiser> GetOrganiserById(int id)
        {
            return await _context.Organisers.FindAsync(id);
        }
        public async Task<Organiser> AddOrganiser(DummyOrganiser organiser)
        {
            var newOrganiser = new Organiser
            {
                FirstName = organiser.FirstName,
                Surname = organiser.Surname,
                PhoneNumber = organiser.PhoneNumber,
                CompanyName = organiser.CompanyName,
                Email = organiser.Email
            };
            _context.Organisers.Add(newOrganiser);
            await _context.SaveChangesAsync();
            return newOrganiser;
        }
        public async Task<Organiser> UpdateOrganiser(int id, DummyOrganiser organiser)
        {
            var existing = await _context.Organisers.FindAsync(id);
            if (existing == null) return null;

            existing.FirstName = organiser.FirstName;
            existing.Surname = organiser.Surname;
            existing.PhoneNumber = organiser.PhoneNumber;
            existing.CompanyName = organiser.CompanyName;
            existing.Email = organiser.Email;

            await _context.SaveChangesAsync();
            return existing;
        }
        public async Task<bool> DeleteOrganiser(int id)
        {
            var organiser = await _context.Organisers.FindAsync(id);
            if (organiser == null)
            {
                return false;
            }
            _context.Organisers.Remove(organiser);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
