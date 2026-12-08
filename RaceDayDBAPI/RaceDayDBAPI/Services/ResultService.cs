using RaceDayDBAPI.Data;
using RaceDayDBAPI.Interfaces;
using RaceDayDBAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace RaceDayDBAPI.Services
{
    public class ResultService : IResultService
    {
        private readonly RaceDayDbContext _context;
        public ResultService(RaceDayDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Result>> GetAllResultsAsync()
        {
            return await _context.Results.ToListAsync();
        }

        public async Task<Result?> GetResultByIdAsync(int resultId)
        {
            Result? result = await _context.Results.FindAsync(resultId);
            if (result == null) return null;
            return result;
        }

        public async Task<Result?> CreateResultAsync(Result result)
        {
            Result r = new Result
            {
                EnrollmentId = result.EnrollmentId,
                RaceTimeInMins = result.RaceTimeInMins,
                Position = result.Position
            };
            bool enrollmentExists = await _context.Enrollments.AnyAsync(e => e.EnrollmentId == result.EnrollmentId);

            if (!enrollmentExists)
            {
                return null; // A result needs an enrollment and in this case, the enrollment does not exist.
            }
            try
            {
                _context.Results.Add(r);
                await _context.SaveChangesAsync();
                return r;
            }
            catch (DbUpdateException)
            {
                return null; // Handle any database update exceptions
            }
        }

        public async Task<Result?> UpdateResultAsync(int resultId, Result result)
        {
            Result? existingResult = await _context.Results.FindAsync(resultId);
            if (existingResult == null) return null;
            existingResult.EnrollmentId = result.EnrollmentId;
            existingResult.RaceTimeInMins = result.RaceTimeInMins;
            existingResult.Position = result.Position;
            try
            {
                await _context.SaveChangesAsync();
                return existingResult;
            }
            catch (DbUpdateException)
            {
                return null; // Handle any database update exceptions
            }
        }

        public async Task<bool> DeleteResultAsync(int resultId)
        {
            Result? result = await _context.Results.FindAsync(resultId);
            if (result == null) return false;
            _context.Results.Remove(result);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
