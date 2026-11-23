using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.DataAccess.Model
{
    public class Account
    {
        public int Id { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Email { get; set; }
        public int Phone { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Role { get; set; }
        public decimal Balance { get; set; }

        public Account(int inId, string inFirstname, string inLastname, string inEmail, int inPhone, DateOnly inDateOfBirth, string inRole, decimal inBalance)
        {
            Id = inId;
            Firstname = inFirstname;
            Lastname = inLastname;
            Email = inEmail;
            Phone = inPhone;
            DateOfBirth = inDateOfBirth;
            Role = inRole;
            Balance = inBalance;
        }
        public Account() { }
    }
}
