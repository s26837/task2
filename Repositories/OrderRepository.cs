using Microsoft.EntityFrameworkCore;
using task2.Context;
using task2.Models;

namespace task2.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly task2Context _context;

    public OrderRepository(task2Context context)
    {
        _context = context;
    }

    public async Task<Order?> GetOrderByIdAsync(int id)
    {
        return await _context.Orders.FindAsync(id);
    }

    public async Task<Order?> GetOrderWithDetailsAsync(int id)
    {
        return await _context.Orders
            .Include(o => o.OrderProducts)
                .ThenInclude(op => op.IdProductNavigation)
            .FirstOrDefaultAsync(o => o.IdOrder == id);
    }

    public async Task<Order> AddOrderAsync(Order order)
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task AddOrderProductAsync(OrderProduct orderProduct)
    {
        _context.OrderProducts.Add(orderProduct);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Order>> GetAllOrdersAsync()
    {
        return await _context.Orders
            .Include(o => o.OrderProducts)
                .ThenInclude(op => op.IdProductNavigation)
            .ToListAsync();
    }
}
