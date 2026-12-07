using BetBetter.RestService.DTO;

namespace BetBetter.RestService.BusinessLogic.Interfaces
{
    public interface ITransactionLogic
    {
        Task<int> DepositAsync(CreateTransactionDTO newTransaction);

        Task<int> WithdrawAsync(CreateTransactionDTO newTransaction);
    }
}
