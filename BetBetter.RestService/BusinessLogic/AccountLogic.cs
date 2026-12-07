using BetBetter.RestService.DTO;
using BetBetter.DataAccess.Model;
using BetBetter.DataAccess.DatabaseAccess.Interfaces;
using BetBetter.RestService.BusinessLogic.Interfaces;

namespace BetBetter.RestService.BusinessLogic
{
    public class AccountLogic : IAccountLogic
    {
        private readonly IAccountAccess _accountAccess;

        public AccountLogic(IAccountAccess inAccountAccess)
        {
            _accountAccess = inAccountAccess;
        }
        public AccountDTO? GetAccountByEmail(string email)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<AccountDTO?>? GetAllAccounts()
        {
            IEnumerable<AccountDTO?>? foundAccounts = null;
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
    }
}