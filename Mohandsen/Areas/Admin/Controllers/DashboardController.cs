using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mohandsen.Services;

namespace Mohandsen.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = ApplicationPolicies.AdminOnly)]
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public async Task<IActionResult> Index()
        {
            var summary = await _dashboardService.GetSummaryAsync();
            return View(summary);
        }
    }
}
