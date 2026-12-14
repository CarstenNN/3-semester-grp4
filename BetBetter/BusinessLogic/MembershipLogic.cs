using BetBetter.MVC.Model;
using BetBetter.MVC.ServiceAccess;

namespace BetBetter.MVC.BusinessLogic
{
    public class MembershipLogic : IMembershipLogic
    {
        private readonly IMembershipServiceAccess _membershipServiceAccess;

        public MembershipLogic(IMembershipServiceAccess membershipServiceAccess)
        {
            _membershipServiceAccess = membershipServiceAccess;
        }

        public async Task<bool> JoinBettingGroupAsync(JoinBettingGroup newMembership)
        {
            return await _membershipServiceAccess.JoinBettingGroupAsync(newMembership);
        }
    }
}