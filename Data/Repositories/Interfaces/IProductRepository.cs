using JWTWebApi.Models;

namespace JWTWebApi.Data.Repositories.Interfaces
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<IEnumerable<Product>> GetProductsByCategoryAsync(string category);
        Task<IEnumerable<Product>> GetProductsInStockAsync();
        Task<IEnumerable<Product>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice);
        Task<Product> GetProductWithOrdersAsync(int productId);
        Task UpdateStockAsync(int productId, int quantity);
    }
}
