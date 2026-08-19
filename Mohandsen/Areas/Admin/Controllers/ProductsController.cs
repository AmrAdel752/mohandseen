using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mohandsen.Services;
using Mohandsen.ViewModels.Products;

namespace Mohandsen.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = ApplicationPolicies.AdminOnly)]
    public class ProductsController : Controller
    {
        private readonly IProductCatalogService _productCatalogService;
        private readonly ICategoryService _categoryService;

        public ProductsController(IProductCatalogService productCatalogService, ICategoryService categoryService)
        {
            _productCatalogService = productCatalogService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productCatalogService.GetAllForAdminAsync();
            return View(products);
        }

        public async Task<IActionResult> Create()
        {
            await PopulateCategoriesAsync();
            return View(new ProductInput());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductInput input)
        {
            if (!ModelState.IsValid)
            {
                await PopulateCategoriesAsync();
                return View(input);
            }

            try
            {
                await _productCatalogService.CreateAsync(input);
            }
            catch (FileUploadValidationException ex)
            {
                ModelState.AddModelError(nameof(input.Image), ex.Message);
                await PopulateCategoriesAsync();
                return View(input);
            }

            TempData["AdminSuccess"] = "تم إضافة المنتج بنجاح.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var input = await _productCatalogService.GetForEditAsync(id);
            if (input == null)
            {
                return NotFound();
            }

            await PopulateCategoriesAsync();
            return View(input);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductInput input)
        {
            if (id != input.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                await PopulateCategoriesAsync();
                return View(input);
            }

            try
            {
                var updated = await _productCatalogService.UpdateAsync(input);
                if (!updated)
                {
                    return NotFound();
                }
            }
            catch (FileUploadValidationException ex)
            {
                ModelState.AddModelError(nameof(input.Image), ex.Message);
                await PopulateCategoriesAsync();
                return View(input);
            }

            TempData["AdminSuccess"] = "تم تحديث المنتج بنجاح.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _productCatalogService.DeleteAsync(id);
            TempData["AdminSuccess"] = deleted ? "تم حذف المنتج." : "تعذر إيجاد المنتج.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateCategoriesAsync()
        {
            ViewBag.Categories = await _categoryService.GetAllAsync();
        }
    }
}
