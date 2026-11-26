using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace BetBetter.DataAccess.DatabaseAccess
{
    public interface ITransactionAccess
    {
        int Deposit(Transaction newTransaction);

        int Withdraw(Transaction newTransaction);
    }
}
