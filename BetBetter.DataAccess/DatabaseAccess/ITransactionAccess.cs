using System;
using System.Collections.Generic;
using System.Text;
using BetBetter.DataAccess.Model;

namespace BetBetter.DataAccess.DatabaseAccess
{
    public interface ITransactionAccess
    {
        int Deposit(Transaction newTransaction);

        int Withdraw(Transaction newTransaction);
    }
}
