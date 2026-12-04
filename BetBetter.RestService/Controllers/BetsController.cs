using BetBetter.RestService.BusinessLogic;
using BetBetter.RestService.DTO;
using Microsoft.AspNetCore.Mvc;

namespace BetBetter.RestService.Controllers;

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
    public ActionResult<int> CreateBet([FromBody] CreateBetDTO bet)
    {
        if (bet.AccountId <= 0 || bet.MatchId <= 0 || bet.Amount <= 0)
        {
            return BadRequest("Insert a valid account, match and a value bigger than 0.");
        }

        if (bet.Selection != "1" && bet.Selection != "X" && bet.Selection != "2")
        {
            return BadRequest("Invalid bet selection.");
        }

        try
        {
            return Ok(_betLogic.CreateBet(bet));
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
}
