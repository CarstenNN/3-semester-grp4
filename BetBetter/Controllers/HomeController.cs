using BetBetter.Models;
using BetBetter.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Net.Http.Json;

namespace BetBetter.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public HomeController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Account()
        {
            const int accountId = 1;
            var model = new AccountDashboardViewModel();
            var client = _httpClientFactory.CreateClient("BetBetterApi");

            try
            {
                using var accountResponse = await client.GetAsync($"api/Accounts/{accountId}");
                if (accountResponse.StatusCode == System.Net.HttpStatusCode.NoContent)
                {
                    model.ErrorMessage = "No account was found.";
                    return View(model);
                }

                if (!accountResponse.IsSuccessStatusCode)
                {
                    model.ErrorMessage = "Could not load the account details.";
                    return View(model);
                }

                model.Account = await accountResponse.Content.ReadFromJsonAsync<AccountViewModel>();
                if (model.Account is null)
                {
                    model.ErrorMessage = "No account was found.";
                    return View(model);
                }

                using var betsResponse = await client.GetAsync($"api/Bets/account/{accountId}/active");
                if (!betsResponse.IsSuccessStatusCode)
                {
                    model.ErrorMessage = "Could not load active bets.";
                    return View(model);
                }

                model.ActiveBets = await betsResponse.Content.ReadFromJsonAsync<List<ActiveBetViewModel>>() ?? [];
            }
            catch (HttpRequestException)
            {
                model.ErrorMessage = "The REST API is unavailable. Start the REST project to load account details.";
            }
            catch (TaskCanceledException)
            {
                model.ErrorMessage = "The REST API request timed out while loading account details.";
            }

            return View(model);
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult PlaceBetPage()
        {
            return View("PlaceBet");
        }

        [HttpPost]
        public async Task<IActionResult> PlaceBet([FromBody] BetRequest request)
        {
            if (request is null || request.MatchId <= 0 || request.Amount <= 0)
            {
                return BadRequest(new { error = "Tilføj en gyldig kamp og en værdi større end 0." });
            }

            if (request.Selection is not ("1" or "X" or "2"))
            {
                return BadRequest(new { error = "Ugyldig bet valg." });
            }

            // Hardcoded account som placere et bet, og det er account 1, som er til test formål. I den rigtig applikation ville man hente accountId fra den loggede bruger.
            var bet = new
            {
                accountId = 1,
                matchId = request.MatchId,
                amount = request.Amount,
                selection = request.Selection
            };

            try
            {
                var client = _httpClientFactory.CreateClient("BetBetterApi");
                var response = await client.PostAsJsonAsync("api/Bets", bet);

                if (!response.IsSuccessStatusCode)
                {
                    var message = await response.Content.ReadAsStringAsync();
                    return StatusCode((int)response.StatusCode, new { error = message.Trim('"') });
                }

                var result = await response.Content.ReadAsStringAsync();
                return Ok(new { message = result.Trim('"') });
            }
            catch (HttpRequestException)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    error = "REST API is unavailable. Start the REST project and connect to the required network/database."
                });
            }
            catch (TaskCanceledException)
            {
                return StatusCode(StatusCodes.Status504GatewayTimeout, new
                {
                    error = "The REST API request timed out."
                });
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
