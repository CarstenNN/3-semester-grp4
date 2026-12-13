namespace BetBetter.MVC.Model
{
    public class Transaction
    {
        // Da vi primært håndtere repræsentation af data og ikke forretningslogic
        // så har vi valgt at bruge en implicit parameterløs constructor i vores Models
        public int AccountId { get; set; }
        public decimal Amount { get; set; }
    }
}
