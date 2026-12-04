using BetBetter.DataAccess.DatabaseAccess;
using BetBetter.DataAccess.Model;
using BetBetter.Models;
using BetBetter.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace BetBetter.Controllers
{
    public class HomeController : Controller
    {
        private readonly BetAccess _betAccess;

        public HomeController(IConfiguration configuration)
        {
            _betAccess = new BetAccess(configuration);
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult PlaceBet()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SelectRole(string role)
        {
            if (role != "User" && role != "Admin")
            {
                return BadRequest("Invalid role selection.");
            }

            HttpContext.Session.SetString("SelectedRole", role);

            return role == "Admin"
                ? RedirectToAction(nameof(Admin))
                : RedirectToAction(nameof(PlaceBet));
        }

        [HttpGet]
        public IActionResult Admin()
        {
            if (HttpContext.Session.GetString("SelectedRole") != "Admin")
            {
                return RedirectToAction(nameof(Index));
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Account()
        {
            var model = new AccountDashBoardViewModel();
            return View(model);
        }

        [HttpPost]
        public IActionResult PlaceBet([FromBody] BetRequest request)
        {
            if (request is null || request.MatchId <= 0 || request.Amount <= 0)
            {
                return BadRequest("Insert a valid match and a valid value bigger than 0.");
            }

            if (request.Selection != "1" && request.Selection != "X" && request.Selection != "2")
            {
                return BadRequest("Invalid bet selection.");
            }

            var bet = new Bet
            {
                AccountId = 1,
                MatchId = request.MatchId,
                Amount = request.Amount,
                Selection = request.Selection
            };

            try
            {
                int betId = _betAccess.CreateBet(bet);
                return Ok(new { betId });
            }
            catch (ArgumentException exception)
            {
                return BadRequest(exception.Message);
            }
            catch (InvalidOperationException exception)
            {
                return BadRequest(exception.Message);
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
