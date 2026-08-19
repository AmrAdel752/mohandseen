using Mohandsen.ViewModels.QuoteRequests;

namespace Mohandsen.ViewModels.Admin
{
    public class DashboardViewModel
    {
        public int TotalProducts { get; set; }
        public int TotalCategories { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalRequests { get; set; }
        public int PendingRequests { get; set; }
        public int UnderReviewRequests { get; set; }
        public int QuotedRequests { get; set; }
        public int CompletedRequests { get; set; }
        public int TotalReviews { get; set; }
        public int UnreadContactMessages { get; set; }
        public IReadOnlyList<QuoteRequestSummaryViewModel> RecentRequests { get; set; } = Array.Empty<QuoteRequestSummaryViewModel>();
    }
}
