using JWTWebApi.Dtos.OrderDto;

namespace JWTWebApi.Services.Interfaces
{
    public interface IOrderService
    {
        Task<OrderResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<OrderResponseDto>> GetAllAsync();
        Task<IEnumerable<OrderResponseDto>> GetByUserIdAsync(int userId);
        Task<OrderResponseDto> CreateAsync(int userId, OrderCreateDto createDto);
        Task<OrderResponseDto> UpdateAsync(int id, OrderUpdateDto updateDto);
        Task DeleteAsync(int id);
        Task<OrderResponseDto> UpdateOrderStatusAsync(int id, string status);
    }
}
