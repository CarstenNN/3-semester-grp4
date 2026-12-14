using BetBetter.DataAccess.Model;
using BetBetter.RestService.DTO;

namespace BetBetter.RestService.ModelConvert
{
    public static class MatchDTOConvert
    {
        public static IEnumerable<MatchDTO?>? GetMatchDTOCollection(IEnumerable<Match> inMatches, bool withId)
        {
            List<MatchDTO>? matchDTOCollection = null; // Har ændret fra List<MatchDTO?>? så elementerne i samlingen ikke må være null
            if (inMatches is not null && inMatches.Any())
            {
                matchDTOCollection = [];
                MatchDTO? tempDTO;
                foreach (Match match in inMatches)
                {
                    if (match is not null)
                    {
                        tempDTO = ModelConvert.MatchDTOConvert.ConvertToMatchDTO(match, withId);
                        if (tempDTO != null)
                        {
                            matchDTOCollection.Add(tempDTO); // Har lavet en null-kontrol i inden tempDTO tilføjes. Dette Eliminerede CS8619 warning.
                        }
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
                
                aMatchDTO.HomeTeam = inMatch.HomeTeam; // Implementeret i forbindelse med hold visning i WebClient
                aMatchDTO.AwayTeam = inMatch.AwayTeam; // Implementeret i forbindelse med hold visning i WebClient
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