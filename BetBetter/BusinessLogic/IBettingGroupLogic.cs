using BetBetter.MVC.Model;

namespace BetBetter.MVC.BusinessLogic
{
    public interface IBettingGroupLogic
    {
        Task<IEnumerable<BettingGroup>> GetAllBettingGroupsAsync();
    }
}