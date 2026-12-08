using RaceDayDBAPI.Models;

namespace RaceDayDBAPI.Interfaces
{
    public interface IResultService
    {
        public Task<IEnumerable<Result>> GetAllResultsAsync();
        public Task<Result?> GetResultByIdAsync(int resultId);
        public Task<Result?> CreateResultAsync(Result result);
        public Task<Result?> UpdateResultAsync(int resultId, Result result);
        public Task<bool> DeleteResultAsync(int resultId);
    }
}
