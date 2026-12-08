using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.DataAccess.Model
{
    public class Match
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
    

        public Match(int inId, int inTeam1Id,
                int inTeam2Id, DateTime inKickoff,
                decimal inOdds1, decimal inOddsX,
                decimal inOdds2, string inFinalResult)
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

        public Match() { }

    }
}
