using RaceDayDBAPI.Data;
using RaceDayDBAPI.Interfaces;
using RaceDayDBAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace RaceDayDBAPI.Services
{
    public class BookingService : IBookingService
    {
        private readonly RaceDayDbContext _context;
        public BookingService(RaceDayDbContext context)
        {
            _context = context;
        }
        // Implement methods for booking operations here
        public async Task<IEnumerable<Booking>> GetAllBookingsAsync()
        {
            return await _context.Bookings.ToListAsync();
        }

        public async Task<Booking?> GetBookingByIdAsync(int id)
        {
            Booking ?booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return null;

            return booking;
        }

        public async Task<Booking?> CreateBookingAsync(Booking newBooking)
        {
            Booking b = new Booking
            {
                EventId = newBooking.EventId,
                LocationId = newBooking.LocationId,
                BookingDate = newBooking.BookingDate
            };
            bool eventExists = await _context.Events.AnyAsync(e => e.EventId == newBooking.EventId);
            bool locationExists = await _context.Locations.AnyAsync(l => l.LocationId == newBooking.LocationId);

            if (!eventExists || !locationExists)
            {
                return null;// Invalid EventId or LocationId
            }

            try
            {
                _context.Bookings.Add(b);
                await _context.SaveChangesAsync();
                return b;
            }
            catch (DbUpdateException)
            {
                return null; // Handle any database update exceptions
            }

        }

        public async Task<Booking?> UpdateBookingAsync(int id, Booking updatedBooking)
        {
            Booking? existingBooking = await _context.Bookings.FindAsync(id);
            if (existingBooking == null) return null;
            existingBooking.EventId = updatedBooking.EventId;
            existingBooking.LocationId = updatedBooking.LocationId;
            existingBooking.BookingDate = updatedBooking.BookingDate;
            try
            {
                await _context.SaveChangesAsync();
                return existingBooking;
            }
            catch (DbUpdateException)
            {
                return null; // Handle any database update exceptions
            }
        }

        public async Task<bool> DeleteBookingAsync(int id)
        {
            Booking? booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return false;
            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
