using BetBetter.RestService.DTO;

public interface IMatchLogic
{
    IEnumerable<MatchDTO>? GetAllMatches();
    MatchDTO? GetMatchById(int id);
    bool UpdateMatch(MatchDTO updatedMatch);
}
