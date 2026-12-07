using System;
using System.Collections.Generic;
using System.Text;
using BetBetter.DataAccess.Model;

namespace BetBetter.DataAccess.DatabaseAccess.Interfaces
{
    public interface ITransactionAccess
    {
        Task<int> DepositAsync(Transaction newTransaction);

        Task<int> WithdrawAsync(Transaction newTransaction);
    }
}
