namespace BetBetter.MVC.Model
{
    public class Bet
    {
        // Da vi primært håndtere repræsentation af data og ikke forretningslogic
        // så har vi valgt at bruge en implicit parameterløs constructor i vores Models
        public int AccountId { get; set; }
        public int MatchId { get; set; }
        public decimal Amount { get; set; }
        public decimal OddsAtPlacement { get; set; }
        public string Selection { get; set; } = string.Empty;
    }
}
