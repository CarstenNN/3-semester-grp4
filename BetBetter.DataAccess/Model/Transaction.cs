using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace BetBetter.DataAccess.Model
{
    public class Transaction
    {

        // Unikt id for hver transaktion
        public int TransaktionId { get; set; }

        public decimal Amount { get; set; }

        public DateTime Date { get; set; }

        public TransactionType Type { get; set; }

        // Foreign key til Account, fortæller hvilken konto transaktionen tilhører
        public int AccountId { get; set; }

        // Account må ikke være null, da en transaktion altid skal tilhøre en konto
        public Account Account { get; set; } = null!;
        

        public enum TransactionType
        {
            Deposit,
            Withdrawal
        }

    }
}
