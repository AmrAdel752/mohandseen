using Microsoft.AspNetCore.Mvc;
using Mohandsen.Services;

namespace Mohandsen.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductCatalogService _productCatalogService;

        public ProductsController(IProductCatalogService productCatalogService)
        {
            _productCatalogService = productCatalogService;
        }

        public async Task<IActionResult> Index(string? q, int? categoryId)
        {
            var catalog = await _productCatalogService.GetCatalogAsync(q, categoryId);
            return View(catalog);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _productCatalogService.GetDetailsAsync(id);
            return product == null ? NotFound() : View(product);
        }
    }
}
