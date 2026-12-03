using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.DataAccess.Model
{
    public class Bet
    {
        public int Id { get; set; }

        public int AccountId { get; set; }

        public int MatchId { get; set; }

        public decimal Amount { get; set; }

        public decimal OddsAtPlacement { get; set; }

        public string Selection { get; set; }

        public DateTime Kickoff { get; set; }

        public string Team1Name { get; set; } = string.Empty;

        public string Team2Name { get; set; } = string.Empty;

        public Bet(int inAccountId, int inMatchId,
                   decimal inAmount, decimal inOddsAtPlacement,
                   string inSelection)
        {
            AccountId = inAccountId;
            MatchId = inMatchId;
            Amount = inAmount;
            OddsAtPlacement = inOddsAtPlacement;
            Selection = inSelection;
        }

        public Bet() 
        {
            Selection = string.Empty;
        }
    }
}
