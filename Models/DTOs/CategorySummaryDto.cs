public class CategorySummaryDto {
    public int Id { get; set; }
    public string CategoryName { get; set; } = null!;
    public List<ProductItemDto> Products { get; set; } = new();
}

public class ProductItemDto {
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public int OrderCount { get; set; } 
}   