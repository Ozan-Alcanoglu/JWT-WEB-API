using System.ComponentModel.DataAnnotations;

namespace JWTWebApi.Dtos.OrderDto
{
    public class OrderUpdateDto
    {
        [MaxLength(20)]
        public string? Status { get; set; }

        [MaxLength(500)]
        public string? ShippingAddress { get; set; }

        [MaxLength(500)]
        public string? BillingAddress { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }
    }
}
