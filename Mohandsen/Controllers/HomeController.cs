using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mohandsen.Models;
using System.Diagnostics;

namespace Mohandsen.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }


        public IActionResult Steel()
        {
            return View();
        }

        public IActionResult Bluk_Cement()
        {
            return View();
        }

        public IActionResult Cement_Block()
        {
            return View();
        }

        public IActionResult Ready_Mixed_Concrete()
        {
            return View();
        }

        public IActionResult Red_Block()
        {
            return View();
        }

        public IActionResult Solid_Cement_Block()
        {
            return View();
        }

        public IActionResult EnterLock()
        {
            return View();
        }

        public IActionResult Sand()
        {
            return View();
        }

        public IActionResult Eleccric()
        {
            return View();
        }

        public IActionResult PurchaseRequest()
        {
            return RedirectToAction("Create", "PurchaesRequests");
        }

        public IActionResult Terms()
        {
            return View();

        }

    }
}
