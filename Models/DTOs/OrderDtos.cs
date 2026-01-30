namespace task2.Models.DTOs;


public class CreateOrderRequestDto
{
    public string Email { get; set; } = null!;
    public List<OrderItemDto> Items { get; set; } = new();
}


public class OrderItemDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class OrderResponseDto
{
    public int Id { get; set; }
    public string Status { get; set; } = null!;
    public string ClientEmail { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public List<OrderProductDetailDto> Products { get; set; } = new();
}


public class OrderProductDetailDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = null!;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public decimal Subtotal { get; set; }
}
