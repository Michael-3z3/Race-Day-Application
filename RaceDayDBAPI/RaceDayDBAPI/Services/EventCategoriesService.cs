using RaceDayDBAPI.Data;
using RaceDayDBAPI.Interfaces;
using RaceDayDBAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace RaceDayDBAPI.Services
{
    public class EventCategoriesService : IEventCategoriesService
    {
        private readonly RaceDayDbContext _context;

        public EventCategoriesService(RaceDayDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<EventCategories>> GetAllEventCategoriesAsync()
        {
            return await _context.EventCategories.ToListAsync();
        }
        public async Task<EventCategories?> GetEventCategoryByIdAsync(int id)
        {
            return await _context.EventCategories.FindAsync(id);
        }
        public async Task<EventCategories> CreateEventCategoryAsync(EventCategories eventCategory)
        {
            EventCategories ec = new EventCategories
            {
                EventId = eventCategory.EventId,
                CategoryId = eventCategory.CategoryId,
                DateOfCreation = DateTime.Now
            };
            bool CategoryIDExists = await _context.Categories.AnyAsync(c => c.CategoryId == eventCategory.CategoryId);
            bool EventIDExists = await _context.Events.AnyAsync(e => e.EventId == eventCategory.EventId);

            if (!CategoryIDExists || !EventIDExists)
            {
                return null; // Return null if either the CategoryId or EventId does not exist
            }

            _context.EventCategories.Add(ec);
            await _context.SaveChangesAsync();
            return ec;
        }

        public async Task<EventCategories?> UpdateEventCategoryAsync(int id, EventCategories eventCategory)
        {
            var existingEventCategory = await _context.EventCategories.FindAsync(id);
            if (existingEventCategory == null)
            {
                return null;
            }
            existingEventCategory.EventId = eventCategory.EventId;
            existingEventCategory.CategoryId = eventCategory.CategoryId;
            await _context.SaveChangesAsync();
            return existingEventCategory;
        }

        public async Task<bool> DeleteEventCategoryAsync(int id)
        {
            var eventCategory = await _context.EventCategories.FindAsync(id);
            if (eventCategory == null)
            {
                return false;
            }
            _context.EventCategories.Remove(eventCategory);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
