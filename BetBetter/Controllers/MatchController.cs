using BetBetter.MVC.BusinessLogic;
using BetBetter.MVC.Model;
using Microsoft.AspNetCore.Mvc;

namespace BetBetter.MVC.Controllers
{
    public class MatchController : Controller
    {
        private readonly IMatchLogic _matchLogic;

        public MatchController(IMatchLogic matchLogic)
        {
            _matchLogic = matchLogic;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<Match> foundMatches = await _matchLogic.GetAllMatchesAsync();

            return View(foundMatches);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            Match? foundMatch = await _matchLogic.GetMatchByIdAsync(id);

            if (foundMatch == null)
            {
                return NotFound();
            }

            return View(foundMatch);
        }
    }
}