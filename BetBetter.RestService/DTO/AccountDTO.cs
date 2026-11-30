namespace BetBetter.RestService.DTO
{
    public class AccountDTO
    {
        public int Id { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Email { get; set; }
        public int Phone { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Role { get; set; }
        public decimal Balance { get; set; }
        public int? BettingGroupId { get; set; } // Nullable, da en konto ikke nødvendigvis skal være tilknyttet en bettinggruppe

        public AccountDTO(int inId, string inFirstname, string inLastname, string inEmail, int inPhone, DateOnly inDateOfBirth, string inRole, decimal inBalance, int? bettingGroup = null)
        {
            Id = inId;
            Firstname = inFirstname;
            Lastname = inLastname;
            Email = inEmail;
            Phone = inPhone;
            DateOfBirth = inDateOfBirth;
            Role = inRole;
            Balance = inBalance;
            BettingGroupId = bettingGroup;
        }

        public AccountDTO() { }

        public AccountDTO(string firstname, string lastname, string email, int phone, DateOnly dateOfBirth, string role, decimal balance, int? bettingGroupId = null)
        {
            Firstname = firstname;
            Lastname = lastname;
            Email = email;
            Phone = phone;
            DateOfBirth = dateOfBirth;
            Role = role;
            Balance = balance;
            BettingGroupId = bettingGroupId;
        }
    }
}

