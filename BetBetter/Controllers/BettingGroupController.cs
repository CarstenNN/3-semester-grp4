using Microsoft.AspNetCore.Mvc;

namespace BetBetter.MVC.Controllers
{
    public class BettingGroupController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return RedirectToAction("BettingGroup", "Home");
        }
    }
}
