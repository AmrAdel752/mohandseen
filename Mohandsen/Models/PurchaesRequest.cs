using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Mohandsen.Models
{
    public class PurchaesRequest
    {
        [Key]
        public int ID_PR { get; set; }

        [StringLength(30)]
        public string? RequestNumber { get; set; }

        public string? CutomerName { get; set; }
        public string? Address { get; set; }
        public int? Mobile { get; set; }

        [StringLength(30)]
        public string? ContactPhone { get; set; }

        public string? Email { get; set; }
        public int? Qty { get; set; }
        public string? Unit { get; set; }
        public DateTime RequestDate { get; set; }
        public RequestStatus Status { get; set; } = RequestStatus.Pending;
        public string? PayTerms { get; set; }
        public string? Notes { get; set; }

        public string? CustomerUserId { get; set; }
        public IdentityUser? CustomerUser { get; set; }

        public ICollection<QuoteRequestItem> Items { get; set; } = new List<QuoteRequestItem>();
    }
}
