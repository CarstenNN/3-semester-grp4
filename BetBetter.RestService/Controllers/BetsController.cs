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
