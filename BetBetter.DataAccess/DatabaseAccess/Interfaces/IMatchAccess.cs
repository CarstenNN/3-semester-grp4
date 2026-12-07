using BetBetter.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;


namespace BetBetter.DataAccess.DatabaseAccess.Interfaces
{
    public interface IMatchAccess
    {
        Match? GetMatchById(int targetId);
        IEnumerable<Match>? GetMatchesAll();
        bool UpdateMatch(Match updatedMatch);
    }
}
