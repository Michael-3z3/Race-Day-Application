using RaceDayDBAPI.DTOs;
using RaceDayDBAPI.Models;

namespace RaceDayDBAPI.Interfaces
{
    public interface IOrganiserService
    {
        public Task<List<Organiser>> GetAllOrganisers();
        public Task<Organiser> GetOrganiserById(int id);
        public Task<Organiser> AddOrganiser(DummyOrganiser organiser);
        public Task<Organiser> UpdateOrganiser(int id, DummyOrganiser organiser);
        public Task<bool> DeleteOrganiser(int id);
    }
}
