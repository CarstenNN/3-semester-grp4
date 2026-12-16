using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;
using static BetBetter.DataAccess.Model.Transaction;

namespace BetBetter.DataAccess.Model
{
    public class Account
    {
        public int Id { get; set; }
        public string Firstname { get; set; } = string.Empty; // Uden string.Empty får vi CS8618 i vores parameterløse constructor
        public string Lastname { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Phone { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Role { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public int? BettingGroupId { get; set; } // Nullable, da en konto ikke nødvendigvis skal være tilknyttet en bettinggruppe

        public Account(int inId, string inFirstname, string inLastname, string inEmail, int inPhone, DateOnly inDateOfBirth, string inRole, decimal inBalance, int? bettingGroup)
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
        public Account() { }

    }
}