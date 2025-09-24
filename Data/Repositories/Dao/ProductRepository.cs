using JWTWebApi.Models;
using JWTWebApi.Data.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using JWTWebApi.Data.Database;

namespace JWTWebApi.Data.Repositories.Dao
{
    public class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public ProductRepository(ApplicationDbContext context) : base(context)
        {
            _dbContext = context;
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(string category)
        {
            return await _dbContext.Products
                .Where(p => p.Category == category)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsInStockAsync()
        {
            return await _dbContext.Products
                .Where(p => p.StockQuantity > 0)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        {
            return await _dbContext.Products
                .Where(p => p.Price >= minPrice && p.Price <= maxPrice)
                .ToListAsync();
        }

        public async Task<Product> GetProductWithOrdersAsync(int productId)
        {
            var product = await _dbContext.Products
                .Include(p => p.OrderItems)
                .ThenInclude(oi => oi.Order)
                .FirstOrDefaultAsync(p => p.Id == productId);

            return product ?? throw new KeyNotFoundException($"Product with ID {productId} not found");
        }

        public async Task UpdateStockAsync(int productId, int quantity)
        {
            var product = await GetByIdAsync(productId);
            product.StockQuantity = quantity;
            await UpdateAsync(product);
        }
    }
}
