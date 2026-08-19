using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mohandsen.Services;

namespace Mohandsen.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Policy = ApplicationPolicies.AdminOnly)]
    public class ContactMessagesController : Controller
    {
        private readonly IContactService _contactService;

        public ContactMessagesController(IContactService contactService)
        {
            _contactService = contactService;
        }

        public async Task<IActionResult> Index()
        {
            var messages = await _contactService.GetAllAsync();
            return View(messages);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkRead(int id)
        {
            await _contactService.MarkReadAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _contactService.DeleteAsync(id);
            TempData["AdminSuccess"] = deleted ? "تم حذف الرسالة." : null;
            TempData["AdminError"] = deleted ? null : "الرسالة غير موجودة.";
            return RedirectToAction(nameof(Index));
        }
    }
}
