using BetBetter.DataAccess.Model;
using BetBetter.RestService.DTO;

namespace BetBetter.RestService.ModelConvert
{
    public class TransactionDTOConvert
    {
        public static Transaction ConvertToTransaction(CreateTransactionDTO createDTO, Transaction.TransactionType transactionType)
        {
            return new Transaction
            {
                AccountId = createDTO.AccountId,
                Amount = createDTO.Amount,
                Type = transactionType
            };
        }
    }
}
