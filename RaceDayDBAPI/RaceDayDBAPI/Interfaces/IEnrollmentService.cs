using RaceDayDBAPI.Models;

namespace RaceDayDBAPI.Interfaces
{
    public interface IEnrollmentService
    {
        public Task<IEnumerable<Enrollment>> GetAllEnrollmentsAsync();
        public Task<Enrollment?> GetEnrollmentByIdAsync(int id);
        public Task<Enrollment?> CreateEnrollmentAsync(Enrollment enrollment);
        public Task<Enrollment?> UpdateEnrollmentAsync(int id, Enrollment enrollment);
        public Task<bool> DeleteEnrollmentAsync(int id);
    }
}
