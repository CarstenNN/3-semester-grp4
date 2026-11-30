using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace BetBetter.DataAccess.Model
{



    public class Transaction
    {

        public enum TransactionType
        {
            Deposit,
            Withdraw
        }

        public int Id { get; set; }

        public int AccountId { get; set; }

        public decimal Amount { get; set; }

        public DateTime Date { get; set; }

        public TransactionType Type { get; set; }


        public Transaction ()
        {

        }

        public Transaction (int inAccountId, decimal inAmount, TransactionType inType)
        {
            AccountId = inAccountId;
            Amount = inAmount;
            Type = inType;
        }



        // Foreign key til Account, fortæller hvilken konto transaktionen tilhøre
        
        //// Account må ikke være null, da en transaktion altid skal tilhøre en konto
        //public Account Account { get; set; } = null!;




    }
}
