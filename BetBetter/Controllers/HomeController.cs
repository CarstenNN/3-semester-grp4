using BetBetter.DataAccess.Model;
using BetBetter.Models;
using BetBetter.MVC.Controllers;
using BetBetter.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;

namespace BetBetter.Controllers
{
    public class HomeController : Controller
    {
        // FirsDemoAccount er accountid1 og SecondDemoAccountId er accountid2, som er de to demo accounts, der kan vælges imellem.
        // De bruger accountid 1 og 2 i databasen gennem selecteduserId, som er den valgte account, der bruges til at placere bets og join betting groups.
        private const int FirstDemoAccountId = 1;
        private const int SecondDemoAccountId = 2;
        private readonly HttpClient _httpClient;
        private readonly IAccountController _accountController;

        private int SelectedUserId => HttpContext.Session.GetInt32("SelectedUserId") ?? FirstDemoAccountId;

        // HttpClientFactory bruges til at oprette en HttpClient, som bruges til at sende HTTP-forespørgsler til REST API'en.
        // IHttpClientFactory bruges til dependency injection gennem HomeController constructoren, hvilket gør det nemmere at genbruge HttpClient og teste controlleren.
        public HomeController(IHttpClientFactory httpClientFactory, IAccountController accountController)
        {
            _httpClient = httpClientFactory.CreateClient("RestService");
            _accountController = accountController;
        }

        public async Task<IActionResult> Index()
        {
            var model = new UserSelectionViewModel();
            try
            {
                Account? firstUser = await _accountController.GetAccountById(FirstDemoAccountId);
                Account? secondUser = await _accountController.GetAccountById(SecondDemoAccountId);

                if (firstUser is null || secondUser is null)
                {
                    model.ErrorMessage = "The two demo users could not be found.";
                    return View(model);
                }

                model.Users.Add(firstUser);
                model.Users.Add(secondUser);
            }
            catch (HttpRequestException)
            {
                model.ErrorMessage = "Users are temporarily unavailable. Please make sure the REST service is running and try again.";
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult PlaceBet()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SelectUser(int userId)
        {
            if (userId != FirstDemoAccountId && userId != SecondDemoAccountId)
            {
                return BadRequest("Invalid user selection.");
            }

            HttpContext.Session.SetInt32("SelectedUserId", userId);
            return RedirectToAction(nameof(Account));
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Account()
        {
            var model = new AccountDashBoardViewModel();
            try
            {
                Account? user = await _accountController.GetAccountById(SelectedUserId);
                if (user is null)
                {
                    return NotFound();
                }

                model.Account = new AccountViewModel
                {
                    Id = user.Id,
                    Firstname = user.Firstname,
                    Lastname = user.Lastname,
                    Balance = user.Balance
                };
            }
            catch (HttpRequestException)
            {
                model.ErrorMessage = "Your account is temporarily unavailable. Please make sure the REST service is running and try again.";
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> BettingGroup()
        {
            HttpResponseMessage response;
            try
            {
                response = await _httpClient.GetAsync("api/BettingGroups");
            }
            catch (HttpRequestException)
            {
                ViewBag.BettingGroupError = "Betting groups are temporarily unavailable. Please make sure the REST service is running and try again.";
                ViewBag.BettingGroupMessage = TempData["BettingGroupMessage"];
                return View(new List<BettingGroup>());
            }

            using (response)
            {
                response.EnsureSuccessStatusCode();
                List<BettingGroup> groups = response.StatusCode == HttpStatusCode.NoContent
                    ? []
                    : await response.Content.ReadFromJsonAsync<List<BettingGroup>>() ?? [];

                ViewBag.BettingGroupMessage = TempData["BettingGroupMessage"];
                return View(groups);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> JoinBettingGroup(int bettingGroupId)
        {
            if (bettingGroupId <= 0)
            {
                return BadRequest("Invalid betting group ID.");
            }

            try
            {
                using HttpResponseMessage response = await _httpClient.PutAsJsonAsync("api/BettingGroups/join", new
                {
                    AccountId = SelectedUserId,
                    BettingGroupId = bettingGroupId
                });

                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    TempData["BettingGroupMessage"] = "Could not join this group. It may be full or your account may already belong to a group.";
                }
                else
                {
                    response.EnsureSuccessStatusCode();
                    TempData["BettingGroupMessage"] = "You joined the betting group.";
                }
            }
            catch (HttpRequestException)
            {
                TempData["BettingGroupMessage"] = "Could not reach the betting service. Please make sure it is running and try again.";
            }

            return RedirectToAction(nameof(BettingGroup));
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
                AccountId = SelectedUserId,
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

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });


        }
    }
}
