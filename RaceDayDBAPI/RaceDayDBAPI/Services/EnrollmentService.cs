using RaceDayDBAPI.Data;
using RaceDayDBAPI.Interfaces;
using RaceDayDBAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace RaceDayDBAPI.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly RaceDayDbContext _context;
        public EnrollmentService(RaceDayDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Enrollment>> GetAllEnrollmentsAsync()
        {
            return await _context.Enrollments.ToListAsync();
        }

        public async Task<Enrollment?> GetEnrollmentByIdAsync(int id)
        {
            return await _context.Enrollments.FindAsync(id);
        }

        public async Task<Enrollment> CreateEnrollmentAsync(Enrollment enrollment)
        {
            // Validate foreign keys
            bool eventCategoriesIdExists = await _context.EventCategories.AnyAsync(ec => ec.EventCategoriesId == enrollment.EventCategoriesId);
            bool participantIdExists = await _context.Participants.AnyAsync(p => p.ParticipantId == enrollment.ParticipantId);

            if (!eventCategoriesIdExists || !participantIdExists)
            {
                return null; // Invalid FK references
            }

            // Prevent duplicate enrollment
            bool alreadyEnrolled = await _context.Enrollments
                .AnyAsync(e => e.ParticipantId == enrollment.ParticipantId &&
                               e.EventCategoriesId == enrollment.EventCategoriesId);
            if (alreadyEnrolled) return null;

            var en = new Enrollment
            {
                EventCategoriesId = enrollment.EventCategoriesId,
                ParticipantId = enrollment.ParticipantId,
                EnrollmentDate = enrollment.EnrollmentDate
            };

            try
            {
                _context.Enrollments.Add(en);
                await _context.SaveChangesAsync();
                return en;
            }
            catch (DbUpdateException ex)
            {
                // For future logging incase i need to.
                return null;
            }
        }
        public async Task<Enrollment?> UpdateEnrollmentAsync(int id, Enrollment enrollment)
        {
            var existingEnrollment = await _context.Enrollments.FindAsync(id);
            if (existingEnrollment == null)
            {
                return null; // Return null if the enrollment does not exist
            }
            try
            {
                existingEnrollment.EventCategoriesId = enrollment.EventCategoriesId;
                existingEnrollment.ParticipantId = enrollment.ParticipantId;
                existingEnrollment.EnrollmentDate = enrollment.EnrollmentDate;
                await _context.SaveChangesAsync();
                return existingEnrollment;
            }
            catch (DbUpdateException)
            {
                return null;// Return null if there was an error updating the enrollment
            }
        }

        public async Task<bool> DeleteEnrollmentAsync(int id)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null)
            {
                return false;
            }
            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}