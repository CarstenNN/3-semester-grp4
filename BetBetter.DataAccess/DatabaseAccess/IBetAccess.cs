using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using BetBetter.DataAccess.Model;

namespace BetBetter.DataAccess.DatabaseAccess
{
    public interface IBetAccess
    {
        int CreateBet(Bet newBet, IsolationLevel isolationLevel = IsolationLevel.Serializable);
        IEnumerable<Bet> GetActiveBets(int accountId);
    }
}
