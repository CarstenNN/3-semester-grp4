using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.DataAccess.Model
{
    internal class Wallet
    {
        public decimal Balance { get; set; }
        public decimal deposit { get; set; }
        public decimal withdraw { get; set; }


        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be greater than zero.");
            }
            Balance = Balance + amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be greater than zero.");
            }
            if (Balance < amount)
            {
                throw new InvalidOperationException("Insufficient balance.");
            }
            Balance = Balance - amount;
        }
    }
}
