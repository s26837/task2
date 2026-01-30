using task2.Models;

namespace task2.Repositories;

public interface IOrderRepository
{
    Task<Order?> GetOrderByIdAsync(int id);
    Task<Order?> GetOrderWithDetailsAsync(int id);
    Task<Order> AddOrderAsync(Order order);
    Task AddOrderProductAsync(OrderProduct orderProduct);
    Task<IEnumerable<Order>> GetAllOrdersAsync();
}
