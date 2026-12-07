using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.ClientDesktop.Model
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
        public int? BettingGroupId { get; set; } // Nullable, da en konto ikke nødvendigvis skal være tilknyttet en bettinggruppe

        public Account(int inId, string inFirstname, string inLastname, string inEmail, int inPhone, DateOnly inDateOfBirth, string inRole, decimal inBalance, int? bettingGroup = null)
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

        public Account(string firstname, string lastname, string email, int phone, DateOnly dateOfBirth, string role, decimal balance, int? bettingGroupId = null)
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

        public override string ToString()
        {
            if (this.BettingGroupId != null)
            {
                return $"{Firstname} er med i gruppenr. {BettingGroupId}";
            }
            else
            {
                return $"{Firstname} er ikke i en gruppe";
            }
        }
    }
}