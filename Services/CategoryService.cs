using task2.Models;
using task2.Models.DTOs;
using task2.Repositories;

namespace task2.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<IEnumerable<CategoryResponseDto>> GetAllCategoriesAsync()
    {
        var categories = await _categoryRepository.GetAllCategoriesAsync();

        return categories.Select(c => new CategoryResponseDto
        {
            Id = c.IdCategory,
            Name = c.Name,
            ProductCount = c.Products.Count
        });
    }

    public async Task<CategoryDetailDto?> GetCategoryByIdAsync(int id)
    {
        var category = await _categoryRepository.GetCategoryWithProductsAsync(id);

        if (category == null) return null;

        return new CategoryDetailDto
        {
            Id = category.IdCategory,
            Name = category.Name,
            Products = category.Products.Select(p => new ProductInCategoryDto
            {
                Id = p.IdProduct,
                Name = p.Name,
                Price = p.Price
            }).ToList()
        };
    }

    public async Task<CategoryResponseDto> CreateCategoryAsync(CreateCategoryRequestDto dto)
    {
        var category = new Category
        {
            Name = dto.Name
        };

        var created = await _categoryRepository.AddCategoryAsync(category);

        return new CategoryResponseDto
        {
            Id = created.IdCategory,
            Name = created.Name,
            ProductCount = 0
        };
    }
}
