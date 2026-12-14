using BetBetter.MVC.Model;

namespace BetBetter.MVC.BusinessLogic
{
    public interface IBetLogic
    {
        Task<int> CreateBetAsync(Bet newBet);
    }
}