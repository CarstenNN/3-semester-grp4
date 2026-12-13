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

        // En konto kan have mange transaktioner, derfor er der en ICollection af Transaction
        // Transaktionerne er tilknyttet kontoen via AccountId, som er en foreign key i Transaction klassen
        // En transaktion skal altid tilhøre en konto

        public ICollection<Transaction> Transactions { get; set; }
             = new List<Transaction>();

        public void Deposit(decimal amount)
        {

            if (amount <= 0)
            {
                throw new ArgumentNullException("Balance must be higher than 0");
            }

            Balance = Balance + amount;

            Transactions.Add(new Transaction
            {
                AccountId = Id,
                Amount = amount,
                Date = DateTime.Now,
                Type = TransactionType.Deposit
            });
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentNullException("Amount must be higher than 0");
            }

            if (Balance < amount)
            {
                throw new InvalidOperationException("Insufficient funds in your balance");
            }

            Balance = Balance - amount;

            Transactions.Add(new Transaction
            {
                AccountId = Id,
                Amount = amount,
                Date = DateTime.Now,
                Type = TransactionType.Withdraw
            });
        }
    }
}