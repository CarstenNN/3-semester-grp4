using BetBetter.MVC.Model;

namespace BetBetter.MVC.ServiceAccess
{
    public interface ITransactionServiceAccess
    {
        Task<int> DepositAsync(Transaction newTransaction);

        Task<int> WithdrawAsync(Transaction newTransaction);
    }
}
