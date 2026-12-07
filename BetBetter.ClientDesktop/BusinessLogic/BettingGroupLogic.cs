using BetBetter.ClientDesktop.Model;
using BetBetter.ClientDesktop.ServiceAccess;

namespace BetBetter.ClientDesktop.BusinessLogic
{
    public class BettingGroupLogic
    {
        private readonly IBettingGroupAccess _bettingGroupAccess;

        public BettingGroupLogic()
        {
            _bettingGroupAccess = new BettingGroupServiceAccess();
        }

        public async Task<IEnumerable<BettingGroup>?> GetAllBettingGroupsAsync()
        {
            return await _bettingGroupAccess.GetBettingGroupsAsync();
        }
    }
}
