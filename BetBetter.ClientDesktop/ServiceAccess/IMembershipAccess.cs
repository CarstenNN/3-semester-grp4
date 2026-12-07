using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.ClientDesktop.ServiceAccess
{
    public interface IMembershipAccess
    {
        Task<bool> JoinBettingGroupAsync(int accountId, int bettingGroupId);
        Task<bool> LeaveBettingGroupAsync(int accountId);
    }
}
