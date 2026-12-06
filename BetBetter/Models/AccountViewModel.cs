using BetBetter.DataAccess.Model;

namespace BetBetter.MVC.Models
{
    public class UserSelectionViewModel
    {
        public List<Account> Users { get; set; } = [];
        public string? ErrorMessage { get; set; }
    }

    public class AccountDashBoardViewModel
    {
        public AccountViewModel? Account { get; set; }
        public List<ActiveBetViewModel> ActiveBets { get; set; } = [];
        public string? ErrorMessage { get; set; }
    }

    public class AccountViewModel
    {
        public int Id { get; set; }
        public string Firstname { get; set; } = string.Empty;
        public string Lastname { get; set; } = string.Empty;
        public decimal Balance { get; set; }
    }

    public class ActiveBetViewModel
    {
        public int Id { get; set; }
        public int MatchId { get; set; }
        public decimal Amount { get; set; }
        public decimal OddsAtPlacement { get; set; }
        public string Selection { get; set; } = string.Empty;
        public DateTime Kickoff { get; set; }
        public string Team1Name { get; set; } = string.Empty;
        public string Team2Name { get; set; } = string.Empty;
    }
}

   