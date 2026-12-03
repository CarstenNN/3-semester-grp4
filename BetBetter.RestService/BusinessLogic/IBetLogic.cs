using BetBetter.DataAccess.Model;
using BetBetter.RestService.DTO;

namespace BetBetter.RestService.BusinessLogic
{
    public interface IBetLogic
    {
        bool PlaceBet(BetDTO bet);
        IEnumerable<Bet> GetActiveBets(int accountId);
    }
}