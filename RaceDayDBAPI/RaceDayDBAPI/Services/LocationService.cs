using RaceDayDBAPI.Data;
using RaceDayDBAPI.Interfaces;
using RaceDayDBAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace RaceDayDBAPI.Services
{
    public class LocationService : ILocationService
    {
        private readonly RaceDayDbContext _context;
        public LocationService(RaceDayDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Location>> GetAllLocationsAsync()
        {
            return await _context.Locations.ToListAsync();
        }
        public async Task<Location?> GetLocationByIdAsync(int id)
        {
            return await _context.Locations.FindAsync(id);
        }
        public async Task<Location> CreateLocationAsync(Location location)
        {
            _context.Locations.Add(location);
            await _context.SaveChangesAsync();
            return location;
        }
        public async Task<Location?> UpdateLocationAsync(int id, Location location)
        {
            Location? existingLocation = await _context.Locations.FindAsync(id);
            if (existingLocation == null)
            {
                return null;
            }
            existingLocation.LocationId = location.LocationId;
            existingLocation.MeetingPoint = location.MeetingPoint;
            existingLocation.StartingPoint = location.StartingPoint;
            existingLocation.EndingPoint = location.EndingPoint;
            existingLocation.TotalDistanceInKm = location.TotalDistanceInKm;
            existingLocation.MaxParticipants = location.MaxParticipants;
            await _context.SaveChangesAsync();
            return existingLocation;
        }
        public async Task<bool> DeleteLocationAsync(int id)
        {
            Location? location = await _context.Locations.FindAsync(id);
            if (location == null)
            {
                return false;
            }
            _context.Locations.Remove(location);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
