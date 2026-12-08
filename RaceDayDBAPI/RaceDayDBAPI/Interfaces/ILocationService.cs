using RaceDayDBAPI.Models;

namespace RaceDayDBAPI.Interfaces
{
    public interface ILocationService
    {
        public Task<IEnumerable<Location>> GetAllLocationsAsync();
        public Task<Location?> GetLocationByIdAsync(int id);
        public Task<Location> CreateLocationAsync(Location location);
        public Task<Location?> UpdateLocationAsync(int id, Location location);
        public Task<bool> DeleteLocationAsync(int id);

    }
}
