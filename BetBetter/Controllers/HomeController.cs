using BetBetter.Models;
using BetBetter.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Json;

namespace BetBetter.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient _httpClient;

        public HomeController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("RestService");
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
        public IActionResult SelectRole(string role)
        {
            if (role != "User" && role != "Admin")
            {
                return BadRequest("Invalid role selection.");
            }

            HttpContext.Session.SetString("SelectedRole", role);

            return role == "Admin"
                ? RedirectToAction(nameof(Admin))
                : RedirectToAction(nameof(Account));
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

        [HttpGet]
        public IActionResult BettingGroup()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> PlaceBet([FromBody] BetRequest request)
        {
            if (request is null || request.MatchId <= 0 || request.Amount <= 0)
            {
                return BadRequest("Insert a valid match and a valid value bigger than 0.");
            }

            if (request.Selection != "1" && request.Selection != "X" && request.Selection != "2")
            {
                return BadRequest("Invalid bet selection.");
            }

            using HttpResponseMessage response = await _httpClient.PostAsJsonAsync("api/bets", new
            {
                AccountId = 1,
                request.MatchId,
                request.Amount,
                request.Selection
            });

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                string? errorMessage = await response.Content.ReadFromJsonAsync<string>();
                return BadRequest(errorMessage);
            }

            response.EnsureSuccessStatusCode();
            int betId = await response.Content.ReadFromJsonAsync<int>();
            return Ok(new { betId });
        }
    }
}
