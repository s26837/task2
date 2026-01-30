namespace task2.Models.DTOs;


public class CreateProductRequestDto
{
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public int? CategoryId { get; set; }
}

public class UpdateProductRequestDto
{
    public string? Name { get; set; }
    public decimal? Price { get; set; }
    public int? CategoryId { get; set; }
}

public class ProductResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
}


public class ProductListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public string? CategoryName { get; set; }
}
