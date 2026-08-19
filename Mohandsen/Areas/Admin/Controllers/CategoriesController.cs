using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mohandsen.Services;
using Mohandsen.ViewModels.Categories;

namespace Mohandsen.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = ApplicationPolicies.AdminOnly)]
    public class CategoriesController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllForAdminAsync();
            return View(categories);
        }

        public IActionResult Create()
        {
            return View(new CategoryInput());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryInput input)
        {
            if (!ModelState.IsValid)
            {
                return View(input);
            }

            await _categoryService.CreateAsync(input);
            TempData["AdminSuccess"] = "تم إضافة القسم بنجاح.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var input = await _categoryService.GetForEditAsync(id);
            return input == null ? NotFound() : View(input);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoryInput input)
        {
            if (id != input.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(input);
            }

            var updated = await _categoryService.UpdateAsync(input);
            if (!updated)
            {
                return NotFound();
            }

            TempData["AdminSuccess"] = "تم تحديث القسم بنجاح.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var (success, error) = await _categoryService.DeleteAsync(id);
            TempData["AdminSuccess"] = success ? "تم حذف القسم." : null;
            TempData["AdminError"] = success ? null : error;
            return RedirectToAction(nameof(Index));
        }
    }
}
