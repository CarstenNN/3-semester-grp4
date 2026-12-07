using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.DataAccess.DatabaseAccess.Interfaces
{
    public interface IMembershipAccess
    {
        
        Task<bool> JoinBettingGroupAsync(int accountId, int bettingGroupId);
        void LeaveBettingGroup(int accountId);
    }
}
