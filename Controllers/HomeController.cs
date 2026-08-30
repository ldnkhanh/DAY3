using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Ldnk.Models;

namespace Ldnk.Controllers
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

        public IActionResult About()
        {
            ViewBag.Message = "Trang giới thiệu về ứng dụng Ldnk.";
            return View();
        }

        public IActionResult Contact()
        {
            ViewBag.Message = "Thông tin liên hệ.";
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
