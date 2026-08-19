using Mohandsen.Models;

namespace Mohandsen.ViewModels.QuoteRequests
{
    public class QuoteRequestDetailsViewModel
    {
        public int Id { get; set; }
        public string RequestNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? ContactPhone { get; set; }
        public string? Email { get; set; }
        public DateTime RequestDate { get; set; }
        public RequestStatus Status { get; set; }
        public string? PayTerms { get; set; }
        public string? Notes { get; set; }
        public IReadOnlyList<QuoteRequestItemViewModel> Items { get; set; } = Array.Empty<QuoteRequestItemViewModel>();
    }
}
