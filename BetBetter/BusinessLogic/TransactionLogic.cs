using BetBetter.MVC.Model;
using BetBetter.MVC.ServiceAccess;

namespace BetBetter.MVC.BusinessLogic
{
    public class TransactionLogic : ITransactionLogic
    {
        private readonly ITransactionServiceAccess _transactionServiceAccess;

        public TransactionLogic(ITransactionServiceAccess transactionServiceAccess)
        {
            _transactionServiceAccess = transactionServiceAccess;
        }

        public async Task<int> DepositAsync(Transaction newTransaction)
        {
            return await _transactionServiceAccess.DepositAsync(newTransaction);
        }

        public async Task<int> WithdrawAsync(Transaction newTransaction)
        {
            return await _transactionServiceAccess.WithdrawAsync(newTransaction);
        }
    }
}