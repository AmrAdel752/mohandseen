using Mohandsen.Models;

namespace Mohandsen.ViewModels.QuoteRequests
{
    public class QuoteRequestSummaryViewModel
    {
        public int Id { get; set; }
        public string RequestNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? ContactPhone { get; set; }
        public string? Address { get; set; }
        public DateTime RequestDate { get; set; }
        public RequestStatus Status { get; set; }
        public string MaterialSummary { get; set; } = string.Empty;
    }
}
