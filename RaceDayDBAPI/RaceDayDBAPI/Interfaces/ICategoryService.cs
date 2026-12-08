using RaceDayDBAPI.Models;

namespace RaceDayDBAPI.Interfaces
{
    public interface ICategoryService
    {
        public Task<IEnumerable<Category>> GetAllCategoriesAsync();
        public Task<Category?> GetCategoryByIdAsync(int CategoryID);
        public Task<Category> CreateCategoryAsync(Category newCategory);
        public Task<Category?> UpdateCategoryAsync(int id, Category newCategory);
        public Task<bool> DeleteCategoryAsync(int id);
    }
}