using Microsoft.EntityFrameworkCore.Storage;
using task2.Context;
using task2.Models;
using task2.Models.DTOs;
using task2.Repositories;

namespace task2.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly task2Context _context;

    public OrderService(IOrderRepository orderRepository, IProductRepository productRepository, task2Context context)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _context = context;
    }

    public async Task<OrderResponseDto> CreateOrderAsync(CreateOrderRequestDto dto)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            foreach (var item in dto.Items)
            {
                var productExists = await _productRepository.ProductExistsAsync(item.ProductId);
                if (!productExists)
                    throw new ArgumentException($"Product with ID {item.ProductId} does not exist");

                if (item.Quantity <= 0)
                    throw new ArgumentException($"Quantity must be greater than 0 for product {item.ProductId}");
            }
            var order = new Order
            {
                ClientEmail = dto.Email,
                CreatedAt = DateTime.Now
            };

            var createdOrder = await _orderRepository.AddOrderAsync(order);
            foreach (var item in dto.Items)
            {
                var orderProduct = new OrderProduct
                {
                    IdOrder = createdOrder.IdOrder,
                    IdProduct = item.ProductId,
                    Quantity = item.Quantity
                };

                await _orderRepository.AddOrderProductAsync(orderProduct);
            }

            await transaction.CommitAsync();
            var result = await _orderRepository.GetOrderWithDetailsAsync(createdOrder.IdOrder);

            return MapToOrderResponseDto(result!);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<OrderResponseDto?> GetOrderByIdAsync(int id)
    {
        var order = await _orderRepository.GetOrderWithDetailsAsync(id);

        if (order == null) return null;

        return MapToOrderResponseDto(order);
    }

    public async Task<IEnumerable<OrderResponseDto>> GetAllOrdersAsync()
    {
        var orders = await _orderRepository.GetAllOrdersAsync();

        return orders.Select(MapToOrderResponseDto);
    }

    private OrderResponseDto MapToOrderResponseDto(Order order)
    {
        return new OrderResponseDto
        {
            Id = order.IdOrder,
            Status = "Created",
            ClientEmail = order.ClientEmail ?? "",
            CreatedAt = order.CreatedAt ?? DateTime.Now,
            Products = order.OrderProducts.Select(op => new OrderProductDetailDto
            {
                ProductId = op.IdProduct,
                ProductName = op.IdProductNavigation.Name,
                Price = op.IdProductNavigation.Price,
                Quantity = op.Quantity,
                Subtotal = op.IdProductNavigation.Price * op.Quantity
            }).ToList()
        };
    }
}
