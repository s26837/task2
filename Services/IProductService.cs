using task2.Models.DTOs;

namespace task2.Services;

public interface IProductService
{
    Task<IEnumerable<ProductListDto>> GetAllProductsAsync();
    Task<ProductResponseDto?> GetProductByIdAsync(int id);
    Task<ProductResponseDto> CreateProductAsync(CreateProductRequestDto dto);
    Task<ProductResponseDto?> UpdateProductAsync(int id, UpdateProductRequestDto dto);
    Task<bool> DeleteProductAsync(int id);
}
