using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;
using static BetBetter.DataAccess.Model.Transaction;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BetBetter.DataAccess.Model
{
    public class Account
    {
        public int AccountId { get; set; }

        public decimal Balance { get; set; }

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
                AccountId = AccountId,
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
                AccountId = AccountId,
                Amount = amount,
                Date = DateTime.Now,
                Type = TransactionType.Withdrawal
            });
        }
    }
}