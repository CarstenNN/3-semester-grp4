using BetBetter.RestService.DTO;
using BetBetter.DataAccess.DatabaseAccess;
using BetBetter.DataAccess.Model;

namespace BetBetter.RestService.BusinessLogic
{
    public class MembershipLogic : IMembershipLogic
    {
        private readonly IMembershipAccess _membershipAccess;

        public MembershipLogic(IMembershipAccess membershipAccess)
        {
            _membershipAccess = membershipAccess;
        }
        public bool JoinBettingGroup(int accountId, int bettingGroupId)
        {
            return _membershipAccess.JoinBettingGroup(accountId, bettingGroupId);
        }

        public void LeaveBettingGroup(int accountId)
        {
            _membershipAccess.LeaveBettingGroup(accountId);
        }
    }
}
