using BetBetter.DataAccess.Model;
using System;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.DataAccess.DatabaseAccess
{
    
    public class AccountAccess : IAccountAccess
    {
        private readonly string? _connectString;

        public AccountAccess (IConfiguration inConfig)
        {
            _connectString = inConfig.GetConnectionString("BetBetterConnection");
        }
        public IEnumerable<Account>? GetAccountAll()
        {
            throw new NotImplementedException();
        }

        public Account? GetAccountById(int targetId)
        {
            throw new NotImplementedException();
        }
    }
}
