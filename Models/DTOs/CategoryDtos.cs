namespace task2.Models.DTOs;


public class CreateCategoryRequestDto
{
    public string Name { get; set; } = null!;
}


public class CategoryResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int ProductCount { get; set; }
}

public class CategoryDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public List<ProductInCategoryDto> Products { get; set; } = new();
}

public class ProductInCategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
}
