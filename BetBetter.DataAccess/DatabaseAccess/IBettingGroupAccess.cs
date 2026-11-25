using System;
using BetBetter.DataAccess.Model;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;

namespace BetBetter.DataAccess.DatabaseAccess
{
    public interface IBettingGroupAccess
    {
        IEnumerable<BettingGroup> GetBettingGroupAll();
        BettingGroup? GetBettingGroupById(int targetId);
        BettingGroup? GetBettingGroupByName(string targetGroupname);
        void JoinBettingGroup(int accountId, int bettingGroupId);
        void LeaveBettingGroup(int accountId);
    }
}
