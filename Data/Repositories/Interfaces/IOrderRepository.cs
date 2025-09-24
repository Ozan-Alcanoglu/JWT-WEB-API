using JWTWebApi.Models;

namespace JWTWebApi.Data.Repositories.Interfaces
{
    public interface IOrderRepository : IRepository<Order>
    {
        Task<IEnumerable<Order>> GetOrdersByCustomerIdAsync(int customerId);
        Task<IEnumerable<Order>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<Order> GetOrderWithDetailsAsync(int orderId);
        Task UpdateOrderStatusAsync(int orderId, string status);
    }
}
