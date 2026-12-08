using BetBetter.MVC.Model;

namespace BetBetter.MVC.BusinessLogic
{
    public interface ITransactionLogic
    {
        Task<int> DepositAsync(Transaction newTransaction);

        Task<int> WithdrawAsync(Transaction newTransaction);
    }
}