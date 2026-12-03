using BetBetter.DataAccess.DatabaseAccess;
using BetBetter.DataAccess.DatabaseAccess.Interfaces;
using BetBetter.DataAccess.Model;
using BetBetter.RestService.DTO;

namespace BetBetter.RestService.BusinessLogic
{
    public class MatchLogic : IMatchLogic
    {
        private readonly IMatchAccess _matchAccess;

        public MatchLogic(IMatchAccess matchAccess)
        {
            _matchAccess = matchAccess;
        }

        public IEnumerable<MatchDTO>? GetAllMatches()
        {
            IEnumerable<MatchDTO>? foundMatches = null;
            bool withId = true;
            try
            {
                foundMatches = ModelConvert.MatchDTOConvert.GetMatchDTOCollection(_matchAccess.GetMatchesAll(), withId);
            }
            catch
            {
                foundMatches = null;
            }
            return foundMatches;
        }

        public MatchDTO? GetMatchById(int id)
        {
            MatchDTO? foundMatchDTO = null;
            bool withId = true;
            try
            {
                Match? foundMatch = _matchAccess.GetMatchById(id);
                if (foundMatch is not null)
                {
                    if (foundMatch.Id > 0)
                    {
                        foundMatchDTO = ModelConvert.MatchDTOConvert.ConvertToMatchDTO(foundMatch, withId);
                    }
                }
            }
            catch
            {
                foundMatchDTO = null;
            }
            return foundMatchDTO;
        }
    }
}