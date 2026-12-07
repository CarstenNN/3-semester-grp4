using BetBetter.ClientDesktop.ServiceAccess;
using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.ClientDesktop.BusinessLogic
{
    public class MembershipLogic
    {
        private readonly IMembershipAccess _membershipAccess;

        public MembershipLogic()
        {
            _membershipAccess = new MembershipServiceAccess();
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

        public async Task<bool> LeaveBettingGroupAsync(int accountId)
        {
            if (accountId <= 0)
            {
                throw new ArgumentException("Invalid account ID.");
            }
            bool result = await _membershipAccess.LeaveBettingGroupAsync(accountId);
            return result;
        }
    }
}
