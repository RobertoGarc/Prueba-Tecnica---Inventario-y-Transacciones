using System.ComponentModel.DataAnnotations;

namespace ProductService.DTOs
{
    public class ProductCreateUpdateDto
    {
        [Required, MaxLength(200)]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }
        public string? Category { get; set; }
        public string? ImageUrl { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int Stock { get; set; }
    }
}
