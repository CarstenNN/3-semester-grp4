using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.DataAccess.Model
{
    public class Account
    {
        public int Id { get; set; }

        public decimal Balance { get; set; }

        // En konto kan have mange transaktioner, derfor er der en ICollection af Transaction
        // Transaktionerne er tilknyttet kontoen via AccountId, som er en foreign key i Transaction klassen
        // En transaktion skal altid tilhøre en konto

        public ICollection<Transaction> Transactions { get; set; }
             = new List<Transaction>();

    }
}
