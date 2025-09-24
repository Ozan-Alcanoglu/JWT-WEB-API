using System.ComponentModel.DataAnnotations;

namespace JWTWebApi.Dtos.OrderDto
{
    public class OrderItemDto
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }

    public class OrderCreateDto
    {
        [Required]
        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();

        [MaxLength(500)]
        public string? ShippingAddress { get; set; }

        [MaxLength(500)]
        public string? BillingAddress { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }
    }
}
