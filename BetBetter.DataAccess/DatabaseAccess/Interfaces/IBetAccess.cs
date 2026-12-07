using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using BetBetter.DataAccess.Model;

namespace BetBetter.DataAccess.DatabaseAccess.Interfaces
{
    public interface IBetAccess
    {
        Task<int> CreateBetAsync(Bet newBet);
    }
}
