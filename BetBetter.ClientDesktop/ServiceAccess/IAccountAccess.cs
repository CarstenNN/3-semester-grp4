using BetBetter.ClientDesktop.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.ClientDesktop.ServiceAccess
{
    public interface IAccountAccess
    {
        Task<IEnumerable<Account>> GetAccountsAsync(int id = -1);
        Task<int> SaveAccountAsync(Account accountToSave);
    }
}
