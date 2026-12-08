using RaceDayDBAPI.Interfaces;
using RaceDayDBAPI.Data;
using RaceDayDBAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace RaceDayDBAPI.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly RaceDayDbContext _context;

        public CategoryService(RaceDayDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(int CategoryID)
        {
            Category newCategory = await _context.Categories.FindAsync(CategoryID);
            if (newCategory == null) return null;

            return newCategory;
        }

        public async Task<Category?> CreateCategoryAsync(Category newCategory)
        {
            if (!Enum.IsDefined(typeof(TransportType), newCategory.TransportType))
            {
                return null;
            }
            _context.Categories.Add(newCategory);
            await _context.SaveChangesAsync();
            return newCategory;
        }

        public async Task<Category?> UpdateCategoryAsync(int id, Category newCategory)
        {
            Category? update = await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == id);
            if (update == null) return null;

            update.CategoryName = newCategory.CategoryName;
            update.TransportType = newCategory.TransportType;

            try
            {
                await _context.SaveChangesAsync();
                return update;
            }
            catch (DbUpdateException)
            {
                return null;
            }
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            Category ?thisCategory = await _context.Categories.FindAsync(id);
            if (thisCategory == null) return false;

            _context.Categories.Remove(thisCategory);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
