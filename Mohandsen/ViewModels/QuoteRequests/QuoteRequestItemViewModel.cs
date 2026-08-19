namespace Mohandsen.ViewModels.QuoteRequests
{
    public class QuoteRequestItemViewModel
    {
        public string ProductName { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string Unit { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }
}
