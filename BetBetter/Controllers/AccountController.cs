using BetBetter.MVC.BusinessLogic;
using BetBetter.MVC.Controllers;
using BetBetter.MVC.Model;
using Microsoft.AspNetCore.Mvc;

namespace BetBetter.MVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountLogic _accountLogic;

        public AccountController(IAccountLogic accountLogic)
        {
            _accountLogic = accountLogic;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Henter den valgte brugers AccountId fra Session State.
            // Hvis der ikke er valgt en bruger, omdirigeres brugeren
            // til forsiden for at vælge en konto.
            int? accountId = HttpContext.Session.GetInt32("AccountId");

            if (accountId == null)
            {
                return RedirectToAction("Index", "Home");
            }

            Account? foundAccount =
                await _accountLogic.GetAccountByIdAsync(accountId.Value);

            if (foundAccount == null)
            {
                return NotFound();
            }

            return View(foundAccount);
        }
    }
}