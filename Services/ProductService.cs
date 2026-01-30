using task2.Models;
using task2.Models.DTOs;
using task2.Repositories;

namespace task2.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<IEnumerable<ProductListDto>> GetAllProductsAsync()
    {
        var products = await _productRepository.GetAllProductsAsync();

        return products.Select(p => new ProductListDto
        {
            Id = p.IdProduct,
            Name = p.Name,
            Price = p.Price,
            CategoryName = p.IdCategoryNavigation?.Name
        });
    }

    public async Task<ProductResponseDto?> GetProductByIdAsync(int id)
    {
        var product = await _productRepository.GetProductWithDetailsAsync(id);

        if (product == null) return null;

        return new ProductResponseDto
        {
            Id = product.IdProduct,
            Name = product.Name,
            Price = product.Price,
            CategoryId = product.IdCategory,
            CategoryName = product.IdCategoryNavigation?.Name
        };
    }

    public async Task<ProductResponseDto> CreateProductAsync(CreateProductRequestDto dto)
    {
        if (dto.CategoryId.HasValue)
        {
            var categoryExists = await _categoryRepository.CategoryExistsAsync(dto.CategoryId.Value);
            if (!categoryExists)
                throw new ArgumentException($"Category with ID {dto.CategoryId} does not exist");
        }

        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            IdCategory = dto.CategoryId
        };

        var created = await _productRepository.AddProductAsync(product);
        var result = await _productRepository.GetProductWithDetailsAsync(created.IdProduct);

        return new ProductResponseDto
        {
            Id = result!.IdProduct,
            Name = result.Name,
            Price = result.Price,
            CategoryId = result.IdCategory,
            CategoryName = result.IdCategoryNavigation?.Name
        };
    }

    public async Task<ProductResponseDto?> UpdateProductAsync(int id, UpdateProductRequestDto dto)
    {
        var product = await _productRepository.GetProductByIdAsync(id);
        if (product == null) return null;
        if (dto.CategoryId.HasValue)
        {
            var categoryExists = await _categoryRepository.CategoryExistsAsync(dto.CategoryId.Value);
            if (!categoryExists)
                throw new ArgumentException($"Category with ID {dto.CategoryId} does not exist");
        }
        if (dto.Name != null) product.Name = dto.Name;
        if (dto.Price.HasValue) product.Price = dto.Price.Value;
        if (dto.CategoryId.HasValue) product.IdCategory = dto.CategoryId.Value;

        await _productRepository.UpdateProductAsync(product);
        var result = await _productRepository.GetProductWithDetailsAsync(id);

        return new ProductResponseDto
        {
            Id = result!.IdProduct,
            Name = result.Name,
            Price = result.Price,
            CategoryId = result.IdCategory,
            CategoryName = result.IdCategoryNavigation?.Name
        };
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        return await _productRepository.DeleteProductAsync(id);
    }
}
