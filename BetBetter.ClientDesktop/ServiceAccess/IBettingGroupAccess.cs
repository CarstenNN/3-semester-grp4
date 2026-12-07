using BetBetter.ClientDesktop.Model;

namespace BetBetter.ClientDesktop.ServiceAccess
{
    public interface IBettingGroupAccess
    {
        Task<IEnumerable<BettingGroup>?> GetBettingGroupsAsync();
    }
}
