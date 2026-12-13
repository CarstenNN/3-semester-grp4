namespace BetBetter.RestService.DTO
{
    public class MatchDTO
    {
        public int Id { get; set; }
        public int Team1Id { get; set; }
        public int Team2Id { get; set; }
        public string HomeTeam { get; set; } = string.Empty;
        public string AwayTeam { get; set; } = string.Empty;
        public DateTime Kickoff { get; set; }
        public decimal Odds1 { get; set; }
        public decimal OddsX { get; set; }
        public decimal Odds2 { get; set; }
        public string FinalResult { get; set; } = string.Empty;

        public MatchDTO() { }

        public MatchDTO(int inId, int inTeam1Id, int inTeam2Id, DateTime inKickoff,
                        decimal inOdds1, decimal inOddsX, decimal inOdds2, string inFinalResult)
        {
            Id = inId;
            Team1Id = inTeam1Id;
            Team2Id = inTeam2Id;
            Kickoff = inKickoff;
            Odds1 = inOdds1;
            OddsX = inOddsX;
            Odds2 = inOdds2;
            FinalResult = inFinalResult;
        }

        public MatchDTO(int team1Id, int team2Id, DateTime kickoff, decimal odds1, decimal oddsX, decimal odds2, string finalResult)
        {
            Team1Id = team1Id;
            Team2Id = team2Id;
            Kickoff = kickoff;
            Odds1 = odds1;
            OddsX = oddsX;
            Odds2 = odds2;
            FinalResult = finalResult;
        }
    }
}