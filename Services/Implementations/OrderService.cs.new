using JWTWebApi.Dtos.OrderDto;
using JWTWebApi.Models;
using JWTWebApi.Data.Repositories.Interfaces;
using JWTWebApi.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace JWTWebApi.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUserRepository _userRepository;

        public OrderService(
            IOrderRepository orderRepository,
            IProductRepository productRepository,
            IUserRepository userRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _userRepository = userRepository;
        }

        public async Task<OrderResponseDto> GetByIdAsync(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null)
                throw new KeyNotFoundException($"Order with ID {id} not found");

            return await MapToResponseDtoAsync(order);
        }

        public async Task<IEnumerable<OrderResponseDto>> GetAllAsync()
        {
            var orders = await _orderRepository.GetAllAsync();
            var responseDtos = new List<OrderResponseDto>();
            foreach (var order in orders)
            {
                responseDtos.Add(await MapToResponseDtoAsync(order));
            }
            return responseDtos;
        }

        public async Task<IEnumerable<OrderResponseDto>> GetByUserIdAsync(int userId)
        {
            var orders = await _orderRepository.FindAsync(o => o.UserId == userId);
            var responseDtos = new List<OrderResponseDto>();
            foreach (var order in orders)
            {
                responseDtos.Add(await MapToResponseDtoAsync(order));
            }
            return responseDtos;
        }

        public async Task<OrderResponseDto> CreateAsync(int userId, OrderCreateDto createDto)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {userId} not found");

            decimal totalAmount = 0;
            var orderItems = new List<OrderItem>();

            foreach (var item in createDto.Items)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                if (product == null)
                    throw new KeyNotFoundException($"Product with ID {item.ProductId} not found");

                if (product.StockQuantity < item.Quantity)
                    throw new InvalidOperationException($"Insufficient stock for product {product.Name}");

                var orderItem = new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                };

                orderItems.Add(orderItem);
                totalAmount += orderItem.UnitPrice * orderItem.Quantity;

                // Update stock
                product.StockQuantity -= item.Quantity;
                await _productRepository.UpdateAsync(product);
            }

            var order = new Order
            {
                UserId = userId,
                TotalAmount = totalAmount,
                ShippingAddress = createDto.ShippingAddress,
                BillingAddress = createDto.BillingAddress,
                Notes = createDto.Notes,
                OrderItems = orderItems
            };

            await _orderRepository.AddAsync(order);
            return await MapToResponseDtoAsync(order);
        }

        public async Task<OrderResponseDto> UpdateAsync(int id, OrderUpdateDto updateDto)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null)
                throw new KeyNotFoundException($"Order with ID {id} not found");

            if (!string.IsNullOrEmpty(updateDto.Status))
                order.Status = updateDto.Status;
            if (!string.IsNullOrEmpty(updateDto.ShippingAddress))
                order.ShippingAddress = updateDto.ShippingAddress;
            if (!string.IsNullOrEmpty(updateDto.BillingAddress))
                order.BillingAddress = updateDto.BillingAddress;
            if (!string.IsNullOrEmpty(updateDto.Notes))
                order.Notes = updateDto.Notes;

            await _orderRepository.UpdateAsync(order);
            return await MapToResponseDtoAsync(order);
        }

        public async Task DeleteAsync(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null)
                throw new KeyNotFoundException($"Order with ID {id} not found");

            // Restore product stock quantities
            foreach (var item in order.OrderItems)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                if (product != null)
                {
                    product.StockQuantity += item.Quantity;
                    await _productRepository.UpdateAsync(product);
                }
            }

            await _orderRepository.DeleteAsync(order);
        }

        public async Task<OrderResponseDto> UpdateOrderStatusAsync(int id, string status)
        {
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null)
                throw new KeyNotFoundException($"Order with ID {id} not found");

            order.Status = status;
            if (status == "Shipped")
                order.ShippedDate = DateTime.UtcNow;
            else if (status == "Delivered")
                order.DeliveredDate = DateTime.UtcNow;

            await _orderRepository.UpdateAsync(order);
            return await MapToResponseDtoAsync(order);
        }

        private async Task<OrderResponseDto> MapToResponseDtoAsync(Order order)
        {
            var user = await _userRepository.GetByIdAsync(order.UserId);
            var orderItemDtos = new List<OrderItemResponseDto>();

            foreach (var item in order.OrderItems)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                orderItemDtos.Add(new OrderItemResponseDto
                {
                    ProductId = item.ProductId,
                    ProductName = product?.Name ?? "Unknown Product",
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    Subtotal = item.UnitPrice * item.Quantity
                });
            }

            return new OrderResponseDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                UserId = order.UserId,
                UserFullName = user != null ? $"{user.FirstName} {user.LastName}" : "Unknown User",
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                ShippingAddress = order.ShippingAddress,
                BillingAddress = order.BillingAddress,
                OrderDate = order.OrderDate,
                ShippedDate = order.ShippedDate,
                DeliveredDate = order.DeliveredDate,
                Notes = order.Notes,
                Items = orderItemDtos
            };
        }
    }
}
