using BetBetter.MVC.Model;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace BetBetter.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SelectAccount(int accountId)
        {
            if (accountId != 1 && accountId != 2)
            {
                return BadRequest("Ugyldigt konto ID"); // AccountId1 og AccountId2 er valgt som test konti i vores simulerede login.
            }

            // Gemmer den valgte brugers AccountId i sessionen,
            // så øvrige Controllers kan identificere den valgte
            // testbruger uden et egentligt loginsystem.
            HttpContext.Session.SetInt32("AccountId", accountId);

            return RedirectToAction("Index", "Match"); // // Når brugeren er valgt og AccountId er gemt i sessionen, bliver brugeren omdirigeret til Match oversigten.
        }
    }
}
