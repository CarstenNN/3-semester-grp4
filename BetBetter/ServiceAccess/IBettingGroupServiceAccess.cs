using BetBetter.MVC.Model;

namespace BetBetter.MVC.ServiceAccess
{
    public interface IBettingGroupServiceAccess
    {
        Task<IEnumerable<BettingGroup>> GetAllBettingGroupsAsync();
    }
}