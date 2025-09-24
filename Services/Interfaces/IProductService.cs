using JWTWebApi.Dtos.ProductDto;

namespace JWTWebApi.Services.Interfaces
{
    public interface IProductService
    {
        Task<ProductResponseDto> GetByIdAsync(int id);
        Task<IEnumerable<ProductResponseDto>> GetAllAsync();
        Task<IEnumerable<ProductResponseDto>> GetByCategoryAsync(string category);
        Task<ProductResponseDto> CreateAsync(ProductCreateDto createDto);
        Task<ProductResponseDto> UpdateAsync(int id, ProductUpdateDto updateDto);
        Task DeleteAsync(int id);
        Task<bool> IsInStockAsync(int id, int quantity);
        Task UpdateStockAsync(int id, int quantity);
    }
}
