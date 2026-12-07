using BetBetter.DataAccess.DatabaseAccess.Interfaces;
using BetBetter.DataAccess.Model;
using BetBetter.RestService.BusinessLogic.Interfaces;
using BetBetter.RestService.DTO;
using BetBetter.RestService.ModelConvert;

namespace BetBetter.RestService.BusinessLogic
{
    public class TransactionLogic : ITransactionLogic
    {
        private readonly ITransactionAccess _transactionAccess;

        public TransactionLogic(ITransactionAccess transactionAccess)
        {
            _transactionAccess = transactionAccess;
        }

        public async Task<int> DepositAsync(CreateTransactionDTO newTransaction)
        {
            ValidateTransaction(newTransaction);

            Transaction transaction = TransactionDTOConvert.ConvertToTransaction(newTransaction, Transaction.TransactionType.Deposit);

            return await _transactionAccess.DepositAsync(transaction);
        }

        public async Task<int> WithdrawAsync(CreateTransactionDTO newTransaction)
        {
            ValidateTransaction(newTransaction);

            Transaction transaction = TransactionDTOConvert.ConvertToTransaction(newTransaction, Transaction.TransactionType.Withdraw);

            return await _transactionAccess.WithdrawAsync(transaction);
        }

        private void ValidateTransaction(CreateTransactionDTO newTransaction)
        {
            if (newTransaction == null)
                throw new ArgumentNullException(nameof(newTransaction));

            if (newTransaction.AccountId <= 0)
                throw new ArgumentException("Ugyldigt konto ID");

            if (newTransaction.Amount <= 0)
                throw new ArgumentException("Beløbet skal være større end 0");

            if (decimal.Round(newTransaction.Amount, 2) != newTransaction.Amount)
                throw new ArgumentException("Beløbet må maksimalt have to decimaler");
        }
    }
}