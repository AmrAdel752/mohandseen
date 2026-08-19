using System.ComponentModel.DataAnnotations;

namespace Mohandsen.Models
{
    public class QuoteRequestItem
    {
        public int Id { get; set; }

        public int PurchaesRequestId { get; set; }
        public PurchaesRequest? PurchaesRequest { get; set; }

        public int? ProductId { get; set; }
        public Product? Product { get; set; }

        [Required]
        [StringLength(150)]
        public string ProductName { get; set; } = string.Empty;

        [Range(0.01, 999999)]
        public decimal Quantity { get; set; }

        [Required]
        [StringLength(50)]
        public string Unit { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Notes { get; set; }
    }
}
