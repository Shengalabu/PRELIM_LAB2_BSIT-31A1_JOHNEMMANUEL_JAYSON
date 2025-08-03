using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PRELIM_LAB2.Models;

namespace PRELIM_LAB2.Controllers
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
            // Book instance
            var book = new Book
            {
                Id = 1,
                Title = "The Pragmatic Programmer",
                Author = "Andrew Hunt & David Thomas"
            };

            // Customer instance
            var customer = new Customer
            {
                FirstName = "Alice",
                LastName = "Johnson",
                MiddleName = "M.",
                Title = "Ms.",
                Email = "alice.johnson@example.com"
            };

            // Use tuple to pass both
            var model = (Book: book, Customer: customer);

            return View(model);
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
