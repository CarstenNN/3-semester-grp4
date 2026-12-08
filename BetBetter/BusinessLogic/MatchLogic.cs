using BetBetter.MVC.Model;
using BetBetter.MVC.ServiceAccess;

namespace BetBetter.MVC.BusinessLogic
{
    public class MatchLogic : IMatchLogic
    {
        private readonly IMatchServiceAccess _matchServiceAccess;

        public MatchLogic(IMatchServiceAccess matchServiceAccess)
        {
            _matchServiceAccess = matchServiceAccess;
        }

        public async Task<IEnumerable<Match>> GetAllMatchesAsync()
        {
            return await _matchServiceAccess.GetAllMatchesAsync();
        }

        public async Task<Match?> GetMatchByIdAsync(int id)
        {
            return await _matchServiceAccess.GetMatchByIdAsync(id);
        }
    }
}