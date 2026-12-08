using RaceDayDBAPI.Models;

namespace RaceDayDBAPI.Interfaces
{
    public interface IBookingService
    {
        public Task<IEnumerable<Booking>> GetAllBookingsAsync();
        public Task<Booking?> GetBookingByIdAsync(int id);
        public Task<Booking?> CreateBookingAsync(Booking booking);
        public Task<Booking?> UpdateBookingAsync(int id, Booking booking);
        public Task<bool> DeleteBookingAsync(int id);
    }
}
