using BetBetter.RestService.DTO;
using BetBetter.DataAccess.Model;
using BetBetter.DataAccess.DatabaseAccess.Interfaces;
using BetBetter.RestService.BusinessLogic.Interfaces;

namespace BetBetter.RestService.BusinessLogic
{
    public class MembershipLogic : IMembershipLogic
    {
        private readonly IMembershipAccess _membershipAccess;

        public MembershipLogic(IMembershipAccess membershipAccess)
        {
            _membershipAccess = membershipAccess;
        }
        public async Task<bool> JoinBettingGroupAsync(int accountId, int bettingGroupId)
        {
            if (accountId <= 0 || bettingGroupId <= 0)
            {
                throw new ArgumentException("Invalid account ID or betting group ID.");
            }
            bool result = await _membershipAccess.JoinBettingGroupAsync(accountId, bettingGroupId);

            return result;
        }

        public void LeaveBettingGroup(int accountId)
        {
            if (accountId <= 0)
            {
                throw new ArgumentException("Invalid account ID.");
            }
            _membershipAccess.LeaveBettingGroup(accountId);
        }
    }
}
