using Microsoft.AspNetCore.Mvc;
using Mohandsen.Services;
using Mohandsen.ViewModels.Home;

namespace Mohandsen.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IProductCatalogService _productCatalogService;

        public HomeController(
            ILogger<HomeController> logger,
            IProductCatalogService productCatalogService)
        {
            _logger = logger;
            _productCatalogService = productCatalogService;
        }

        public async Task<IActionResult> Index()
        {
            var catalog = await _productCatalogService.GetCatalogAsync(null, null);
            var model = new HomeViewModel
            {
                FeaturedProducts = await _productCatalogService.GetFeaturedAsync(8),
                Categories = catalog.Categories,
                TotalProducts = catalog.TotalCount
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Terms()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Faq()
        {
            return View();
        }

        [Route("Home/StatusCode/{code:int}")]
        public IActionResult StatusCodePage(int code)
        {
            Response.StatusCode = code;
            ViewData["StatusCode"] = code;
            return View("StatusCode");
        }

        // Legacy material page routes (Phase 5): the catalog is now database-driven under
        // /Products. These redirect old bookmarked/indexed links to a pre-filtered search
        // instead of 404-ing or serving the old static/hard-coded pages.
        public IActionResult Steel() => RedirectToAction("Index", "Products", new { q = "حديد" });
        public IActionResult Bluk_Cement() => RedirectToAction("Index", "Products", new { q = "أسمنت" });
        public IActionResult Cement_Block() => RedirectToAction("Index", "Products", new { q = "بلوك" });
        public IActionResult Ready_Mixed_Concrete() => RedirectToAction("Index", "Products", new { q = "خرسانة" });
        public IActionResult Red_Block() => RedirectToAction("Index", "Products", new { q = "طوب أحمر" });
        public IActionResult Solid_Cement_Block() => RedirectToAction("Index", "Products", new { q = "طوب أسمنتي" });
        public IActionResult EnterLock() => RedirectToAction("Index", "Products", new { q = "بلاط" });
        public IActionResult Sand() => RedirectToAction("Index", "Products", new { q = "رمل" });
        public IActionResult Eleccric() => RedirectToAction("Index", "Products", new { q = "كهرباء" });

        public IActionResult PurchaseRequest()
        {
            return RedirectToAction("Create", "PurchaesRequests");
        }
    }
}
