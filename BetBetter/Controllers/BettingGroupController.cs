using BetBetter.MVC.BusinessLogic;
using BetBetter.MVC.Model;
using Microsoft.AspNetCore.Mvc;

namespace BetBetter.MVC.Controllers
{
    public class BettingGroupController : Controller
    {
        private readonly IBettingGroupLogic _bettingGroupLogic;
        private readonly IMembershipLogic _membershipLogic;

        public BettingGroupController(
            IBettingGroupLogic bettingGroupLogic,
            IMembershipLogic membershipLogic)
        {
            _bettingGroupLogic = bettingGroupLogic;
            _membershipLogic = membershipLogic;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<BettingGroup> foundBettingGroups =
                await _bettingGroupLogic.GetAllBettingGroupsAsync();

            return View(foundBettingGroups);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Join(JoinBettingGroup newMembership)
        {
            int? accountId = HttpContext.Session.GetInt32("AccountId");

            if (accountId == null)
            {
                return RedirectToAction("Index", "Home");
            }

            newMembership.AccountId = accountId.Value;

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            bool joined =
                await _membershipLogic.JoinBettingGroupAsync(newMembership);

            if (joined)
            {
                TempData["SuccessMessage"] =
                    "Du er nu tilmeldt bettinggruppen.";
            }
            else
            {
                TempData["ErrorMessage"] =
                    "Tilmelding mislykkedes. Gruppen kan være fyldt, eller du er allerede medlem af en gruppe.";
            }

            return RedirectToAction("Index");
        }
    }
}