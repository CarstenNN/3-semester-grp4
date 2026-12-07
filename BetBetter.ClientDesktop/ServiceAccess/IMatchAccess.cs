using BetBetter.ClientDesktop.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.ClientDesktop.ServiceAccess
{
    public interface IMatchAccess
    {
        Task<IEnumerable<Match>> GetMatchesAsync(int id = -1);
        Task<int> SaveMatchAsync(Match matchToSave);
        Task<bool> UpdateMatchAsync(Match matchToUpdate);
    }
}
