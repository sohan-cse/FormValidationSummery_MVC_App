using System.Diagnostics;
using FormValidationSummery_MVC_App.Models;
using Microsoft.AspNetCore.Mvc;

namespace FormValidationSummery_MVC_App.Controllers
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
        [HttpPost]
        public IActionResult Index(Customer customer)
        {
            if (ModelState.IsValid)
            {
                // Process the valid form data (e.g., save to database)
                return RedirectToAction("ShowData",customer);
            }
            // If we got this far, something failed; redisplay form with validation errors
            return View(customer);
        }
        public IActionResult ShowData(Customer customer)
        {
            return View(customer);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
