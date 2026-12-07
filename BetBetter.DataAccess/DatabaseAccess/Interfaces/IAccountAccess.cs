using BetBetter.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.DataAccess.DatabaseAccess.Interfaces
{
    public interface IAccountAccess
    {
        IEnumerable<Account?>? GetAccountAll();
        Account? GetAccountById(int targetId);

        Account? GetAccountByEmail(string targetEmail);
        
    }
}
