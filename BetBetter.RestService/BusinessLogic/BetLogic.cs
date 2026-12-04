using BetBetter.DataAccess.DatabaseAccess.Interfaces;
using BetBetter.DataAccess.Model;
using BetBetter.RestService.DTO;

namespace BetBetter.RestService.BusinessLogic;

public class BetLogic : IBetLogic
{
    private readonly IBetAccess _betAccess;

    public BetLogic(IBetAccess betAccess)
    {
        _betAccess = betAccess;
    }

    public int CreateBet(CreateBetDTO bet)
    {
        return _betAccess.CreateBet(new Bet
        {
            AccountId = bet.AccountId,
            MatchId = bet.MatchId,
            Amount = bet.Amount,
            Selection = bet.Selection
        });
    }
}
