using BetBetter.RestService.DTO;
using BetBetter.DataAccess.DatabaseAccess;
using BetBetter.DataAccess.Model;

namespace BetBetter.RestService.BusinessLogic
{
    public class AccountLogic : IAccountLogic
    {
        private readonly IAccountAccess _accountAccess;

        AccountLogic(IAccountAccess inAccountAccess)
        {
            _accountAccess = inAccountAccess;
        }
        public int AddAccount(AccountDTO accountToAdd)
        {
            throw new NotImplementedException();
        }

        public bool DeleteAccountById(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<AccountDTO>? GetAllAccounts()
        {
            IEnumerable<AccountDTO>? foundAccounts = null;
            bool withId = true;
            try
            {
                if (foundAccounts is not null && foundAccounts.Any())
                {
                    foundAccounts = ModelConvert.AccountDTOConvert.GetAccountDTOCollection(_accountAccess.GetAccountAll(), withId);
                }
            }
            catch
            {
                foundAccounts = null;
            }
            return foundAccounts;
        }

        public AccountDTO? GetByFirstName(string firstName)
        {
            throw new NotImplementedException();
        }

        public AccountDTO? GetById(int id)
        {
            AccountDTO? foundAccountDTO = null;
            bool withId = true;
            try
            {
                Account? foundAccount = _accountAccess.GetAccountById(id);
                if (foundAccount is not null)
                {
                    if (foundAccount.Id > 0)
                    {
                        foundAccountDTO = ModelConvert.AccountDTOConvert.GetAccountDTO(foundAccount, withId);
                    }
                    foundAccountDTO = new AccountDTO();
                }
            }
            catch
            {
                foundAccountDTO = null;
            }
            return foundAccountDTO;
        }

        public bool UpdateAccount(AccountDTO account)
        {
            throw new NotImplementedException();
        }
    }
}
