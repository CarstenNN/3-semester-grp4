namespace BetBetter.RestService.DTOs
{
    public class CreateBetDTO
    {
        public int AccountId { get; set; }
        public int MatchId { get; set; }
        public decimal Amount { get; set; }
        public decimal OddsAtPlacement { get; set; }
        public string Selection { get; set; } = string.Empty;
    }
}