using Mohandsen.ViewModels.QuoteRequests;

namespace Mohandsen.Services
{
    public interface IQuoteRequestService
    {
        Task<IReadOnlyList<QuoteRequestSummaryViewModel>> GetAllAsync();
        Task<IReadOnlyList<QuoteRequestSummaryViewModel>> GetByUserAsync(string customerUserId);
        Task<QuoteRequestDetailsViewModel?> GetDetailsAsync(int id);
        Task<EditQuoteRequestInput?> GetEditInputAsync(int id);
        Task<int> CreateAsync(CreateQuoteRequestInput input, string? customerUserId);
        Task<bool> UpdateAsync(EditQuoteRequestInput input);
        Task<bool> DeleteAsync(int id);
    }
}
