namespace BetBetter.MVC.Models
{
    public class BetRequest
    {
        public int MatchId { get; set; }
        public decimal Amount { get; set; }
        public string Selection { get; set; } = string.Empty;
    }
}
