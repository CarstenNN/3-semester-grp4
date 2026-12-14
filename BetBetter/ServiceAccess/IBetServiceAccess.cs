using BetBetter.MVC.Model;

namespace BetBetter.MVC.ServiceAccess
{
    public interface IBetServiceAccess
    {
        Task<int> CreateBetAsync(Bet newBet);
    }
}
