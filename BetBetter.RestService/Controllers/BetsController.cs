using BetBetter.RestService.BusinessLogic.Interfaces;
using BetBetter.RestService.DTO;
using Microsoft.AspNetCore.Mvc;

namespace BetBetter.RestService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BetsController : ControllerBase
    {
        private readonly IBetLogic _betLogic;

        //Constructor for the Bet Controller with dependency injection of the IBetLogic interface
        public BetsController(IBetLogic betLogic)
        {
            _betLogic = betLogic;
        }

        // POST /api/Bets
        [HttpPost]
        public async Task<IActionResult> CreateBet([FromBody] CreateBetDTO newBet)
        {
            IActionResult foundReturn;

            try
            {
                int betId = await _betLogic.CreateBetAsync(newBet);

                foundReturn = StatusCode(201, new { id = betId });
            }
            catch (ArgumentException exception)
            {
                foundReturn = BadRequest(exception.Message);
            }
            catch (InvalidOperationException exception)
                when (exception.Message == "Kampen findes ikke")
            {
                foundReturn = NotFound(exception.Message);
            }
            catch (InvalidOperationException exception)
                when (exception.Message == "Kampen er allerede startet" ||
                      exception.Message == "Ugyldigt odds på kampen" ||
                      exception.Message == "Oddset er ændret. Accepter det nye odds og prøv igen" ||
                      exception.Message == "Konto findes ikke eller saldo er for lav")
            {
                foundReturn = Conflict(exception.Message);
            }

            return foundReturn;
        }


    }
}
