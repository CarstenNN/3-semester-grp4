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
                        tempDTO = GetAccountDTO(account, withId);
                        accountDTOCollection.Add(tempDTO);
                    }
                }
            }
            return accountDTOCollection;
        }

        public static AccountDTO? GetAccountDTO(Account inAccount, bool withId)
        {
            AccountDTO? aAccountDTO = null;
            if (inAccount is not null)
            {
                if (withId)
                {
                    aAccountDTO = new AccountDTO(inAccount.Id, inAccount.Firstname, inAccount.Lastname, inAccount.Email, inAccount.Phone, inAccount.DateOfBirth, inAccount.Role, inAccount.Balance);

                }
                else
                {
                    aAccountDTO = new AccountDTO(inAccount.Firstname, inAccount.Lastname, inAccount.Email, inAccount.Phone, inAccount.DateOfBirth, inAccount.Role, inAccount.Balance);
                }
            }
            return aAccountDTO;
        }
    }
}
