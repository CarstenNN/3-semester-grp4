using BetBetter.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;


namespace BetBetter.DataAccess.DatabaseAccess
{
    public interface IMatchAccess
    {
        Match? GetMatchById(int targetId);
    }
}
