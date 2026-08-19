using Mohandsen.ViewModels.Admin;

namespace Mohandsen.Services
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetSummaryAsync();
    }
}
