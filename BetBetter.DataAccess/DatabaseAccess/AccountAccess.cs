using BetBetter.DataAccess.Model;
using System;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Text;
using Dapper;
using BetBetter.DataAccess.DatabaseAccess.Interfaces;

namespace BetBetter.DataAccess.DatabaseAccess
{

    public class AccountAccess : IAccountAccess
    {
        private readonly string? _connectionString;

        public AccountAccess(IConfiguration inConfig)
        {
            _connectionString = inConfig.GetConnectionString("BetBetterConnection")
                ?? throw new InvalidOperationException("Connectionstring mangler");
        }

        public IEnumerable<Account>? GetAccountAll()
        {
            using (SqlConnection con = new(_connectionString))
            {
                string queryString = "SELECT * FROM Account";
                return con.Query<Account>(queryString).ToList();

            }
        }

        public Account? GetAccountByEmail(string targetEmail)
        {
            using (SqlConnection con = new(_connectionString))
            {
                string queryString = "Select * from Account where email = @email";
                return con.Query<Account>(queryString, new { email = targetEmail }).FirstOrDefault();
            }
        }

        public Account? GetAccountById(int targetId)
        {
            using (SqlConnection con = new(_connectionString))
            {
                string queryString = "Select * from Account where id = @id";
                return con.Query<Account>(queryString, new { id = targetId }).FirstOrDefault();
            }
        }
    }
}
