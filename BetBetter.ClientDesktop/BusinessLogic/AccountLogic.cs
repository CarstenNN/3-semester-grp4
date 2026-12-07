using BetBetter.ClientDesktop.Model;
using BetBetter.ClientDesktop.ServiceAccess;
using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.ClientDesktop.BusinessLogic
{
    public class AccountLogic
    {
        readonly IAccountAccess _accountAccess;

        public AccountLogic()
        {
            _accountAccess = new AccountServiceAccess();
        }

        public async Task<IEnumerable<Account>?> GetAllAccountsAsync()
        {
            IEnumerable<Account>? foundAccounts = null;
            if(_accountAccess != null)
            {
                foundAccounts = await _accountAccess.GetAccountsAsync();
            }
            return foundAccounts;
        }

        public async Task<Account?> GetAccountByIdAsync(int accountId)
        {
            Account? foundAccount = null;
            if (_accountAccess != null)
            {
                IEnumerable<Account>? foundAccounts = await _accountAccess.GetAccountsAsync(accountId);
                if (foundAccounts != null)
                {
                    foundAccount = foundAccounts.FirstOrDefault();
                }
            }
            return foundAccount;
        }
    }
}
