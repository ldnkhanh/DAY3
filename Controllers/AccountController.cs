using Microsoft.AspNetCore.Mvc;
using Ldnk.Models;

namespace Ldnk.Controllers
{
    public class AccountController : Controller
    {
        private List<Account> GetAccounts()
        {
            return new List<Account>
            {
                new Account
                {
                    Id = 1, Name = "Hoàng Anh",
                    Email = "anh@gmail.com", Phone = "0986456789",
                    Address = "Hà Nội",
                    Avatar = Url.Content("~/images/Avatar/01.png"),
                    Gender = 1, Bio = "My name is small",
                    Birthday = new DateTime(1998, 7, 15)
                },
                new Account
                {
                    Id = 2, Name = "Trường Giang",
                    Email = "giang@gmail.com", Phone = "0986456789",
                    Address = "Hà Nội",
                    Avatar = Url.Content("~/images/Avatar/01.png"),
                    Gender = 1, Bio = "My name is small",
                    Birthday = new DateTime(1998, 7, 15)
                },
                new Account
                {
                    Id = 3, Name = "Hoàng Thúy",
                    Email = "thuy@gmail.com", Phone = "0986456789",
                    Address = "Hà Nội",
                    Avatar = Url.Content("~/images/Avatar/01.png"),
                    Gender = 0, Bio = "My name is small",
                    Birthday = new DateTime(1998, 7, 15)
                },
            };
        }
        public IActionResult Index()
        {
            ViewBag.Accounts = GetAccounts();
            return View();
        }

        [Route("ho-so-cua-toi/{id?}", Name = "profile")]
        public IActionResult Profile(int id = 1)
        {
            var account = GetAccounts().FirstOrDefault(ac => ac.Id == id);
            if (account == null) return NotFound();

            ViewBag.account = account;
            return View();
        }
    }
}
