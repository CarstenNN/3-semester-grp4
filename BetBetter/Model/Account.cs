namespace BetBetter.MVC.Model
{
    public class Account
    {
        // Da vi primært håndtere repræsentation af data og ikke forretningslogic
        // så har vi valgt at bruge en implicit parameterløs constructor i vores Models
        public int Id { get; set; }
        public string Firstname { get; set; } = string.Empty;
        public string Lastname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Phone { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Role { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public int? BettingGroupId { get; set; }

    }
}
