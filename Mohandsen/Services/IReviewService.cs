using Mohandsen.ViewModels.Reviews;

namespace Mohandsen.Services
{
    public interface IReviewService
    {
        Task<IReadOnlyList<ReviewViewModel>> GetForProductAsync(int productId);
        Task<(double Average, int Count)> GetRatingSummaryAsync(int productId);
        Task<IReadOnlyDictionary<int, (double Average, int Count)>> GetRatingSummariesAsync(IEnumerable<int> productIds);
        Task<bool> HasUserReviewedAsync(int productId, string userId);
        Task<(bool Success, string? Error)> CreateAsync(ReviewInput input, string userId, string displayName);

        Task<IReadOnlyList<ReviewViewModel>> GetAllForAdminAsync();
        Task<bool> DeleteAsync(int id);
    }
}
