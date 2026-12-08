using RaceDayDBAPI.Models;

namespace RaceDayDBAPI.Interfaces
{
    public interface IEventService
    {
        public Task<IEnumerable<Event>> GetAllEventsAsync();
        public Task<Event?> GetEventByIdAsync(int eventId);
        public Task<Event?> CreateEventAsync(Event newEvent);
        public Task<Event?> UpdateEventAsync(int id, Event eventDetails, IEnumerable<int> categoryIds);
        public Task<Event?> UpdateBannerUrlAsync(int id, string bannerUrl);
        public Task<bool> DeleteEventAsync(int id);
    }
}
