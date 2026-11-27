using BetBetter.RestService.DTO;
using BetBetter.DataAccess.Model;
namespace BetBetter.RestService.ModelConvert
{
    public class AccountDTOConvert
    {
        public static IEnumerable<AccountDTO>? GetAccountDTOCollection(IEnumerable<Account> inAccounts, bool withId)
        {
            List<AccountDTO?>? accountDTOCollection = null;
            if (inAccounts is not null && inAccounts.Any())
            {
                accountDTOCollection = [];
                AccountDTO? tempDTO;
                foreach (Account account in inAccounts)
                {
                    if (account is not null)
                    {
                        tempDTO = ModelConvert.AccountDTOConvert.ConvertToAccountDTO(account, withId);
                        accountDTOCollection.Add(tempDTO);
                    }
                }
            }
            return accountDTOCollection;
        }

        public static AccountDTO? ConvertToAccountDTO(Account inAccount, bool withId)
        {
            AccountDTO? aAccountDTO = null;
            if (inAccount is not null)
            {
                if (withId)
                {
                    aAccountDTO = new AccountDTO(inAccount.Id, inAccount.Firstname, inAccount.Lastname, inAccount.Email, inAccount.Phone, inAccount.DateOfBirth, inAccount.Role, inAccount.Balance, inAccount.BettingGroupId);

                }
                else
                {
                    aAccountDTO = new AccountDTO(inAccount.Firstname, inAccount.Lastname, inAccount.Email, inAccount.Phone, inAccount.DateOfBirth, inAccount.Role, inAccount.Balance, inAccount.BettingGroupId);
                }
            }
            return aAccountDTO;
        }
    }
}
