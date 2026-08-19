using System.ComponentModel.DataAnnotations;

namespace Mohandsen.ViewModels.QuoteRequests
{
    public class CreateQuoteRequestInput
    {
        [Required]
        [StringLength(120)]
        [Display(Name = "Customer name")]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [StringLength(250)]
        [Display(Name = "Delivery location")]
        public string Address { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(30)]
        [Display(Name = "Phone")]
        public string ContactPhone { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        [Display(Name = "Material")]
        public string ProductName { get; set; } = string.Empty;

        [Range(0.01, 999999)]
        public decimal Quantity { get; set; }

        [Required]
        [StringLength(50)]
        public string Unit { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Payment terms")]
        public string? PayTerms { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }
    }
}
