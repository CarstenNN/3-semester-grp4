namespace BetBetter.MVC.Model
{
    public class Match
    {
        // Da vi primært håndtere repræsentation af data og ikke forretningslogic
        // så har vi valgt at bruge en implicit parameterløs constructor i vores Models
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
    }
}
