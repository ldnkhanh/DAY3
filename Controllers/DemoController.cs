using Microsoft.AspNetCore.Mvc;

namespace Ldnk.Controllers
{
    public class DemoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
