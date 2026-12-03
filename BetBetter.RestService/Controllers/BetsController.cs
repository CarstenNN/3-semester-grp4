using BetBetter.RestService.BusinessLogic;
using BetBetter.RestService.DTO;
using Microsoft.AspNetCore.Mvc;

namespace BetBetter.RestService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BetsController : ControllerBase
    {
        private readonly IBetLogic _betLogic;
        public BetsController(IBetLogic betLogic)
        {
            _betLogic = betLogic;
        }

        [HttpGet("account/{accountId:int}/active")]
        public IActionResult GetActiveBets(int accountId)
        {
            if (accountId <= 0)
                return BadRequest("Account id must be greater than 0.");

            return Ok(_betLogic.GetActiveBets(accountId));
        }

        [HttpPost]
        public IActionResult PlaceBet([FromBody] BetDTO bet)
        {
            bool success = _betLogic.PlaceBet(bet);

            if (!success)
            {
                return BadRequest("Failed to place bet.");
            }
            return Ok("Bet placed successfully.");
        }
    }
}
