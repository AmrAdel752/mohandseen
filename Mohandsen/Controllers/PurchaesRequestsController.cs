using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Mohandsen.Services;
using Mohandsen.ViewModels.QuoteRequests;

namespace Mohandsen.Controllers
{
    public class PurchaesRequestsController : Controller
    {
        private readonly IQuoteRequestService _quoteRequestService;
        private readonly UserManager<IdentityUser> _userManager;

        public PurchaesRequestsController(
            IQuoteRequestService quoteRequestService,
            UserManager<IdentityUser> userManager)
        {
            _quoteRequestService = quoteRequestService;
            _userManager = userManager;
        }

        [Authorize(Policy = ApplicationPolicies.AdminOnly)]
        public async Task<IActionResult> Index()
        {
            var requests = await _quoteRequestService.GetAllAsync();
            return View(requests);
        }

        [Authorize]
        public async Task<IActionResult> MyRequests()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return Challenge();
            }

            var requests = await _quoteRequestService.GetByUserAsync(userId);
            return View(requests);
        }

        [Authorize(Policy = ApplicationPolicies.AdminOnly)]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var request = await _quoteRequestService.GetDetailsAsync(id.Value);
            return request == null ? NotFound() : View(request);
        }

        [AllowAnonymous]
        public IActionResult Create(string? productName, string? unit)
        {
            var input = new CreateQuoteRequestInput();
            if (!string.IsNullOrWhiteSpace(productName))
            {
                input.ProductName = productName;
            }
            if (!string.IsNullOrWhiteSpace(unit))
            {
                input.Unit = unit;
            }

            return View(input);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateQuoteRequestInput input)
        {
            if (!ModelState.IsValid)
            {
                return View(input);
            }

            var userId = User.Identity?.IsAuthenticated == true
                ? _userManager.GetUserId(User)
                : null;

            var id = await _quoteRequestService.CreateAsync(input, userId);
            return RedirectToAction(nameof(ThankYou), new { id });
        }

        [AllowAnonymous]
        public IActionResult ThankYou(int id)
        {
            ViewData["RequestId"] = id;
            return View();
        }

        [Authorize(Policy = ApplicationPolicies.AdminOnly)]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var request = await _quoteRequestService.GetEditInputAsync(id.Value);
            return request == null ? NotFound() : View(request);
        }

        [HttpPost]
        [Authorize(Policy = ApplicationPolicies.AdminOnly)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditQuoteRequestInput input)
        {
            if (id != input.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(input);
            }

            var updated = await _quoteRequestService.UpdateAsync(input);
            return updated ? RedirectToAction(nameof(Index)) : NotFound();
        }

        [Authorize(Policy = ApplicationPolicies.AdminOnly)]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var request = await _quoteRequestService.GetDetailsAsync(id.Value);
            return request == null ? NotFound() : View(request);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Policy = ApplicationPolicies.AdminOnly)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deleted = await _quoteRequestService.DeleteAsync(id);
            return deleted ? RedirectToAction(nameof(Index)) : NotFound();
        }
    }
}
