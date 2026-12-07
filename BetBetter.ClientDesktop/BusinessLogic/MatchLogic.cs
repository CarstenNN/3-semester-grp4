using BetBetter.ClientDesktop.Model;
using BetBetter.ClientDesktop.ServiceAccess;
using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.ClientDesktop.BusinessLogic
{

    public class MatchLogic
    {
        readonly IMatchAccess _matchAccess;

        public MatchLogic()
        {
            _matchAccess = new MatchServiceAccess();
        }

        public async Task<IEnumerable<Match>?> GetAllMatchesAsync()
        {
            IEnumerable<Match>? foundMatches = null;
            if (_matchAccess != null)
            {
                foundMatches = await _matchAccess.GetMatchesAsync();
            }
            return foundMatches;
        }

        public async Task<Match?> GetMatchByIdAsync(int matchId)
        {
            Match? foundMatch = null;
            if (_matchAccess != null)
            {
                IEnumerable<Match>? foundMatches = await _matchAccess.GetMatchesAsync(matchId);
                if (foundMatches != null)
                {
                    foundMatch = foundMatches.FirstOrDefault();
                }
            }
            return foundMatch;
        }

        public async Task<bool> UpdateMatchAsync(Match matchToUpdate)
        {
            return await _matchAccess.UpdateMatchAsync(matchToUpdate);
        }
    }
}
