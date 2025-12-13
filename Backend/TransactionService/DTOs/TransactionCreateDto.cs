using System.ComponentModel.DataAnnotations;

namespace TransactionService.DTOs
{
    public class TransactionCreateDto
    {
        [Required]
        public string TransactionType { get; set; } = null!;

        [Required]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(0, double.MaxValue)]
        public decimal UnitPrice { get; set; }

        public string? Details { get; set; }
    }
}
