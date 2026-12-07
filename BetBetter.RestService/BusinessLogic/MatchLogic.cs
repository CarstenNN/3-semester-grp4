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

        public bool UpdateMatch(MatchDTO updatedMatch)
        {
            if (updatedMatch is null || updatedMatch.Id <= 0)
            {
                throw new ArgumentException("Invalid match data");
            }

            if (updatedMatch.Team1Id <= 0 || updatedMatch.Team2Id <= 0 || updatedMatch.Team1Id == updatedMatch.Team2Id)
            {
                throw new ArgumentException("Invalid team IDs");
            }

            if (updatedMatch.Kickoff <= DateTime.Now)
            {
                throw new ArgumentException("Kickoff time must be in the future to update it");
            }

            if (updatedMatch.Odds1 <= 1 || updatedMatch.OddsX <= 1 || updatedMatch.Odds2 <= 1)
            {
                throw new ArgumentException("Odds must be greater than 1"); // Vi skal jo vinde nogle penge
            }

            return _matchAccess.UpdateMatch(ModelConvert.MatchDTOConvert.ConvertToMatch(updatedMatch));
        }
    }
}