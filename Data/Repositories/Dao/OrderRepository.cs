using JWTWebApi.Models;
using JWTWebApi.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using JWTWebApi.Data.Database;

namespace JWTWebApi.Data.Repositories.Dao
{
    public class OrderRepository : BaseRepository<Order>, IOrderRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public OrderRepository(ApplicationDbContext context) : base(context)
        {
            _dbContext = context;
        }

        public async Task<IEnumerable<Order>> GetOrdersByCustomerIdAsync(int userId)
        {
            return await _dbContext.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbContext.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<Order> GetOrderWithDetailsAsync(int orderId)
        {
            var order = await _dbContext.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            return order ?? throw new KeyNotFoundException($"Order with ID {orderId} not found");
        }

        public async Task UpdateOrderStatusAsync(int orderId, string status)
        {
            var order = await GetByIdAsync(orderId);
            order.Status = status;

            if (status == "Shipped")
                order.ShippedDate = DateTime.UtcNow;
            else if (status == "Delivered")
                order.DeliveredDate = DateTime.UtcNow;

            await UpdateAsync(order);
        }
    }
}
