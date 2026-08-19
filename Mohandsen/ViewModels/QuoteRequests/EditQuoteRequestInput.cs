using System.ComponentModel.DataAnnotations;
using Mohandsen.Models;

namespace Mohandsen.ViewModels.QuoteRequests
{
    public class EditQuoteRequestInput
    {
        public int Id { get; set; }

        public string? RequestNumber { get; set; }

        [Required]
        public RequestStatus Status { get; set; }

        [StringLength(100)]
        [Display(Name = "Payment terms")]
        public string? PayTerms { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }
    }
}
