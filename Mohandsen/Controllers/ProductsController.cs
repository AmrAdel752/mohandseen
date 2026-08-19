using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Mohandsen.Services;
using Mohandsen.ViewModels.Reviews;

namespace Mohandsen.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductCatalogService _productCatalogService;
        private readonly IReviewService _reviewService;
        private readonly UserManager<IdentityUser> _userManager;

        public ProductsController(
            IProductCatalogService productCatalogService,
            IReviewService reviewService,
            UserManager<IdentityUser> userManager)
        {
            _productCatalogService = productCatalogService;
            _reviewService = reviewService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string? q, int? categoryId)
        {
            var catalog = await _productCatalogService.GetCatalogAsync(q, categoryId);
            return View(catalog);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _productCatalogService.GetDetailsAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            product.Reviews = await _reviewService.GetForProductAsync(id);

            ViewBag.CanReview = false;
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = _userManager.GetUserId(User);
                ViewBag.CanReview = userId != null && !await _reviewService.HasUserReviewedAsync(id, userId);
            }

            return View(product);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(ReviewInput input)
        {
            if (!ModelState.IsValid)
            {
                TempData["ReviewError"] = "من فضلك اختر تقييم صحيح (١-٥ نجوم).";
                return RedirectToAction(nameof(Details), new { id = input.ProductId });
            }

            var userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return Challenge();
            }

            var displayName = User.Identity?.Name ?? "عميل";
            var (success, error) = await _reviewService.CreateAsync(input, userId, displayName);

            TempData[success ? "ReviewSuccess" : "ReviewError"] = success
                ? "تم إضافة تقييمك، شكرًا لك!"
                : error;

            return RedirectToAction(nameof(Details), new { id = input.ProductId });
        }
    }
}
