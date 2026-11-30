using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.DataAccess.DatabaseAccess.Interfaces
{
    public interface IMembershipAccess
    {
        bool JoinBettingGroup(int accountId, int bettingGroupId);
        void LeaveBettingGroup(int accountId);
    }
}
