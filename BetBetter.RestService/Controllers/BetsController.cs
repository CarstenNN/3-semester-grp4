using BetBetter.DataAccess.DatabaseAccess.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BetBetter.RestService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BetsController : ControllerBase
    {
        private readonly IBetAccess _betAccess;

        //Constructor for the Bet Controller with dependency injection of the IBetLogic interface
        public BetsController(IBetAccess betAccess)
        {
            _betAccess = betAccess;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBet([FromBody] Bet newBet)
        {
            int BetId = await _betAccess.CreateBetAsync(newBet);

            return StatusCode(201, )
        }
    }
}
