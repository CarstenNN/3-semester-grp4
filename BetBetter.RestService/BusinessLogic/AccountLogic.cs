using BetBetter.RestService.DTO;
using BetBetter.DataAccess.Model;
using BetBetter.DataAccess.DatabaseAccess.Interfaces;

namespace BetBetter.RestService.BusinessLogic
{
    public class AccountLogic : IAccountLogic
    {
        private readonly IAccountAccess _accountAccess;

        public AccountLogic(IAccountAccess inAccountAccess)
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
                foundAccounts = ModelConvert.AccountDTOConvert.GetAccountDTOCollection(_accountAccess.GetAccountAll(), withId);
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

        // Retrieves an account by email and converts it to AccountDTO
        public AccountDTO? GetByEmail(string email)
        {
            Account? foundAccount = _accountAccess.GetAccountByEmail(email);
            return foundAccount is null
                ? null
                : ModelConvert.AccountDTOConvert.ConvertToAccountDTO(foundAccount, withId: true);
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
                        foundAccountDTO = ModelConvert.AccountDTOConvert.ConvertToAccountDTO(foundAccount, withId);
                    }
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
