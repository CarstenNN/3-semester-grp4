namespace BetBetter.RestService.DTO
{
    public class BetDTO
    {
        public int AccountId { get; set; }
        public int MatchId { get; set; }
        public decimal Amount { get; set; }
        public string Selection { get; set; } = string.Empty;
    }
}
