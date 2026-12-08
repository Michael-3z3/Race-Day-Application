using RaceDayDBAPI.Data;
using RaceDayDBAPI.Interfaces;
using RaceDayDBAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace RaceDayDBAPI.Services
{
    public class EventService : IEventService
    {
        private readonly RaceDayDbContext _context;

        //Constructor
        public EventService(RaceDayDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Event>> GetAllEventsAsync()
        {
            return await _context.Events.ToListAsync();
        }

        public async Task<Event?> GetEventByIdAsync(int eventId)
        {
            Event ?currentEvent = await _context.Events.FindAsync(eventId);

            if (currentEvent == null) return null;
            return currentEvent;
        }

        public async Task<Event?> CreateEventAsync(Event newEvent)
        {
            bool organiserIdExists = await _context.Organisers.AnyAsync(o => o.OrganiserId == newEvent.OrganiserId);
            if(!organiserIdExists)
            {
                return null;
            }
            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();
            return newEvent;
        }

        public async Task<Event?> UpdateEventAsync(int id, Event eventDetails, IEnumerable<int> categoryIds)
        {
            Event? ev = await _context.Events.FindAsync(id);
            if (ev == null) return null;

            List<int> requestedCategoryIds = categoryIds.Distinct().ToList();
            List<EventCategories> existingEventCategories = await _context.EventCategories
                .Where(eventCategory => eventCategory.EventId == id)
                .ToListAsync();
            List<int> enrolledCategoryIds = await _context.Enrollments
                .Where(enrollment => existingEventCategories
                    .Select(eventCategory => eventCategory.EventCategoriesId)
                    .Contains(enrollment.EventCategoriesId))
                .Join(_context.EventCategories,
                    enrollment => enrollment.EventCategoriesId,
                    eventCategory => eventCategory.EventCategoriesId,
                    (enrollment, eventCategory) => eventCategory.CategoryId)
                .Distinct()
                .ToListAsync();

            if (enrolledCategoryIds.Any(categoryId => !requestedCategoryIds.Contains(categoryId)))
            {
                throw new InvalidOperationException("An event category with enrolments cannot be removed.");
            }

            bool allCategoriesExist = await _context.Categories
                .CountAsync(category => requestedCategoryIds.Contains(category.CategoryId)) == requestedCategoryIds.Count;
            if (!allCategoriesExist)
            {
                throw new InvalidOperationException("One or more selected categories do not exist.");
            }

            // Update the event properties
            ev.OrganiserId = eventDetails.OrganiserId;
            ev.EventName = eventDetails.EventName;
            ev.Description = eventDetails.Description;
            ev.EventDate = eventDetails.EventDate;
            ev.BannerUrl = eventDetails.BannerUrl;

            List<EventCategories> categoriesToRemove = existingEventCategories
                .Where(eventCategory => !requestedCategoryIds.Contains(eventCategory.CategoryId))
                .ToList();
            _context.EventCategories.RemoveRange(categoriesToRemove);

            List<int> categoryIdsToAdd = requestedCategoryIds
                .Except(existingEventCategories.Select(eventCategory => eventCategory.CategoryId))
                .ToList();
            foreach (int categoryId in categoryIdsToAdd)
            {
                _context.EventCategories.Add(new EventCategories
                {
                    EventId = id,
                    CategoryId = categoryId,
                    DateOfCreation = DateTime.Now
                });
            }

            await _context.SaveChangesAsync();
            return ev;
        }

        public async Task<Event?> UpdateBannerUrlAsync(int id, string bannerUrl)
        {
            Event? ev = await _context.Events.FindAsync(id);
            if (ev == null) return null;

            ev.BannerUrl = bannerUrl;
            await _context.SaveChangesAsync();
            return ev;
        }

        public async Task<bool> DeleteEventAsync(int id)
        {
            Event ev = await _context.Events.FindAsync(id);
            if (ev == null) return false;

            _context.Events.Remove(ev);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
