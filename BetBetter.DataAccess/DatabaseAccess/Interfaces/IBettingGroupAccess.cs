using System;
using BetBetter.DataAccess.Model;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;

namespace BetBetter.DataAccess.DatabaseAccess.Interfaces
{
    public interface IBettingGroupAccess
    {
        IEnumerable<BettingGroup> GetBettingGroupAll();
        BettingGroup? GetBettingGroupById(int targetId);
        BettingGroup? GetBettingGroupByName(string targetGroupname);
        int CreateBettingGroup(BettingGroup bettingGroup);
        bool DeleteBettingGroupById(int id);

    }
}
