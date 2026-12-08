using Microsoft.AspNetCore.Mvc;
using RaceDayDBAPI.Interfaces;
using Microsoft.AspNetCore.Authorization;
using RaceDayDBAPI.Models;
using RaceDayDBAPI.Services;

namespace RaceDayDBAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetAllCategories()
        {
            IEnumerable<Category> categories = await _categoryService.GetAllCategoriesAsync();
            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Category>> GetCategoryById(int id)
        {
            Category? currentCategory = await _categoryService.GetCategoryByIdAsync(id);
            if (currentCategory == null)
            {
                return NotFound("Category not Found!");
            }
            return Ok(currentCategory);
        }

        // Creating categories is an admin-only operation
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<Category>> CreateCategory(Category newCategory)
        {
            Category? createdCategory = await _categoryService.CreateCategoryAsync(newCategory);
            if (createdCategory == null)
            {
                return BadRequest("invalid parameters.");
            }
            return CreatedAtAction(nameof(GetCategoryById), new { id = createdCategory.CategoryId }, createdCategory);
        }

        // Updating categories is admin-only
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<ActionResult<Category>> UpdateCategory(int id, Category newCategory)
        {
            Category? updatedCategory = await _categoryService.UpdateCategoryAsync(id, newCategory);
            if (updatedCategory == null)
            {
                return NotFound();
            }
            return Ok(updatedCategory);
        }

        // Deleting categories is admin-only
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteCategory(int id)
        {
            bool deleted = await _categoryService.DeleteCategoryAsync(id);
            if (!deleted)
            {
                return NotFound("Category not Found!");
            }
            return StatusCode(204);
        }
    }
}
