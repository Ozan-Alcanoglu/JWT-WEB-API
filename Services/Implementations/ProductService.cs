using JWTWebApi.Dtos.ProductDto;
using JWTWebApi.Models;
using JWTWebApi.Data.Repositories.Interfaces;
using JWTWebApi.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace JWTWebApi.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ProductResponseDto> GetByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                throw new KeyNotFoundException($"Product with ID {id} not found");

            return MapToResponseDto(product);
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllAsync()
        {
            var products = await _productRepository.GetAllAsync();
            return products.Select(MapToResponseDto);
        }

        public async Task<IEnumerable<ProductResponseDto>> GetByCategoryAsync(string category)
        {
            var products = await _productRepository.FindAsync(p => p.Category == category);
            return products.Select(MapToResponseDto);
        }

        public async Task<ProductResponseDto> CreateAsync(ProductCreateDto createDto)
        {
            var product = new Product
            {
                Name = createDto.Name,
                Description = createDto.Description,
                Price = createDto.Price,
                StockQuantity = createDto.StockQuantity,
                ImageUrl = createDto.ImageUrl,
                Category = createDto.Category,
                Brand = createDto.Brand
            };

            await _productRepository.AddAsync(product);
            return MapToResponseDto(product);
        }

        public async Task<ProductResponseDto> UpdateAsync(int id, ProductUpdateDto updateDto)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                throw new KeyNotFoundException($"Product with ID {id} not found");

            if (!string.IsNullOrEmpty(updateDto.Name))
                product.Name = updateDto.Name;
            if (updateDto.Description != null)
                product.Description = updateDto.Description;
            if (updateDto.Price.HasValue)
                product.Price = updateDto.Price.Value;
            if (updateDto.StockQuantity.HasValue)
                product.StockQuantity = updateDto.StockQuantity.Value;
            if (updateDto.ImageUrl != null)
                product.ImageUrl = updateDto.ImageUrl;
            if (updateDto.Category != null)
                product.Category = updateDto.Category;
            if (updateDto.Brand != null)
                product.Brand = updateDto.Brand;

            product.UpdatedAt = DateTime.UtcNow;
            await _productRepository.UpdateAsync(product);
            return MapToResponseDto(product);
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                throw new KeyNotFoundException($"Product with ID {id} not found");

            await _productRepository.DeleteAsync(product);
        }

        public async Task<bool> IsInStockAsync(int id, int quantity)
        {
            var product = await _productRepository.GetByIdAsync(id);
            return product != null && product.StockQuantity >= quantity;
        }

        public async Task UpdateStockAsync(int id, int quantity)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                throw new KeyNotFoundException($"Product with ID {id} not found");

            if (product.StockQuantity + quantity < 0)
                throw new InvalidOperationException("Insufficient stock");

            product.StockQuantity += quantity;
            product.UpdatedAt = DateTime.UtcNow;
            await _productRepository.UpdateAsync(product);
        }

        private static ProductResponseDto MapToResponseDto(Product product)
        {
            return new ProductResponseDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                ImageUrl = product.ImageUrl,
                Category = product.Category,
                Brand = product.Brand,
                CreatedAt = product.CreatedAt,
                UpdatedAt = product.UpdatedAt,
                IsActive = product.IsActive
            };
        }
    }
}
