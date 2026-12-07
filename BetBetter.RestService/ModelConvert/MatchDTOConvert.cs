using BetBetter.DataAccess.Model;
using BetBetter.RestService.DTO;

namespace BetBetter.RestService.ModelConvert
{
    public static class MatchDTOConvert
    {
        public static IEnumerable<MatchDTO>? GetMatchDTOCollection(IEnumerable<Match> inMatches, bool withId)
        {
            List<MatchDTO?>? matchDTOCollection = null;
            if (inMatches is not null && inMatches.Any())
            {
                matchDTOCollection = [];
                MatchDTO? tempDTO;
                foreach (Match match in inMatches)
                {
                    if (match is not null)
                    {
                        tempDTO = ModelConvert.MatchDTOConvert.ConvertToMatchDTO(match, withId);
                        matchDTOCollection.Add(tempDTO);
                    }
                }
            }
            return matchDTOCollection;
        }

        public static MatchDTO? ConvertToMatchDTO(Match inMatch, bool withId)
        {
            MatchDTO? aMatchDTO = null;
            if (inMatch is not null)
            {
                if (withId)
                {
                    aMatchDTO = new MatchDTO(inMatch.Id, inMatch.Team1Id, inMatch.Team2Id, inMatch.Kickoff, inMatch.Odds1, inMatch.OddsX, inMatch.Odds2, inMatch.FinalResult);
                }
                else
                {
                    aMatchDTO = new MatchDTO(inMatch.Team1Id, inMatch.Team2Id, inMatch.Kickoff, inMatch.Odds1, inMatch.OddsX, inMatch.Odds2, inMatch.FinalResult);
                }
            }
            return aMatchDTO;
        }

        public static Match ConvertToMatch(MatchDTO updatedMatch)
        {
            return new Match(updatedMatch.Id, updatedMatch.Team1Id, updatedMatch.Team2Id, 
                updatedMatch.Kickoff, updatedMatch.Odds1, updatedMatch.OddsX, updatedMatch.Odds2, updatedMatch.FinalResult);
        }
    }
}