using BetBetter.MVC.Model;
using BetBetter.MVC.ServiceAccess;

namespace BetBetter.MVC.BusinessLogic
{
    public class BettingGroupLogic : IBettingGroupLogic
    {
        private readonly IBettingGroupServiceAccess _bettingGroupServiceAccess;

        public BettingGroupLogic(IBettingGroupServiceAccess bettingGroupServiceAccess)
        {
            _bettingGroupServiceAccess = bettingGroupServiceAccess;
        }

        public async Task<IEnumerable<BettingGroup>> GetAllBettingGroupsAsync()
        {
            return await _bettingGroupServiceAccess.GetAllBettingGroupsAsync();
        }
    }
}