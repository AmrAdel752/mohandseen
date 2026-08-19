using Microsoft.AspNetCore.Mvc;
using Mohandsen.Services;
using Mohandsen.ViewModels.Contact;

namespace Mohandsen.Controllers
{
    public class ContactController : Controller
    {
        private readonly IContactService _contactService;

        public ContactController(IContactService contactService)
        {
            _contactService = contactService;
        }

        public IActionResult Index()
        {
            return View(new ContactMessageInput());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ContactMessageInput input)
        {
            if (!ModelState.IsValid)
            {
                return View(input);
            }

            await _contactService.CreateAsync(input);
            TempData["ContactSuccess"] = "تم إرسال رسالتك بنجاح، هنتواصل معاك في أقرب وقت.";
            return RedirectToAction(nameof(Index));
        }
    }
}
