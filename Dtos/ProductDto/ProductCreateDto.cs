using System.ComponentModel.DataAnnotations;

namespace JWTWebApi.Dtos.ProductDto
{
    public class ProductCreateDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }

        [MaxLength(300)]
        public string? ImageUrl { get; set; }

        public string? Category { get; set; }

        public string? Brand { get; set; }
    }
}
