using task2.Models;

namespace task2.Repositories;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllCategoriesAsync();
    Task<Category?> GetCategoryByIdAsync(int id);
    Task<Category?> GetCategoryWithProductsAsync(int id);
    Task<Category> AddCategoryAsync(Category category);
    Task<bool> CategoryExistsAsync(int id);
}
