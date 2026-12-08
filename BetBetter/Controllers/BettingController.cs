using BetBetter.MVC.BusinessLogic;
using BetBetter.MVC.Model;
using Microsoft.AspNetCore.Mvc;

namespace BetBetter.MVC.Controllers
{
    public class BettingController : Controller
    {
        private readonly IBetLogic _betLogic;

        public BettingController(IBetLogic betLogic)
        {
            _betLogic = betLogic;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Bet newBet)
        {
            int? accountId = HttpContext.Session.GetInt32("AccountId");

            if (accountId == null)
            {
                return RedirectToAction("Index", "Home");
            }

            newBet.AccountId = accountId.Value;

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int betId = await _betLogic.CreateBetAsync(newBet);

            TempData["SuccessMessage"] =
                $"Dit bet er oprettet med ID: {betId}";
            
            return RedirectToAction("Index", "Match");  // Omdirigerer brugeren til en anden Controller. Brugeren kan opdaterer siden uden POST-request sendes igen.
        }
    }
}