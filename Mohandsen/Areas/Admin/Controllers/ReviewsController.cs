using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mohandsen.Services;

namespace Mohandsen.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = ApplicationPolicies.AdminOnly)]
    public class ReviewsController : Controller
    {
        private readonly IReviewService _reviewService;

        public ReviewsController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        public async Task<IActionResult> Index()
        {
            var reviews = await _reviewService.GetAllForAdminAsync();
            return View(reviews);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _reviewService.DeleteAsync(id);
            TempData["AdminSuccess"] = deleted ? "تم حذف التقييم." : null;
            TempData["AdminError"] = deleted ? null : "التقييم غير موجود.";
            return RedirectToAction(nameof(Index));
        }
    }
}
