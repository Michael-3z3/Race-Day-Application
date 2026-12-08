using RaceDayDBAPI.Models;

namespace RaceDayDBAPI.Interfaces
{
    public interface IEventCategoriesService
    {
        public Task<IEnumerable<EventCategories>> GetAllEventCategoriesAsync();
        public Task<EventCategories?> GetEventCategoryByIdAsync(int id);
        public Task<EventCategories> CreateEventCategoryAsync(EventCategories eventCategory);
        public Task<EventCategories?> UpdateEventCategoryAsync(int id, EventCategories eventCategory);
        public Task<bool> DeleteEventCategoryAsync(int id);
    }
}
