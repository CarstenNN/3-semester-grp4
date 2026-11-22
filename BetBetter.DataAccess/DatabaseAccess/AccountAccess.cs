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
        private readonly string? _connectionString;

        public AccountAccess(IConfiguration inConfig)
        {
            _connectionString = inConfig.GetConnectionString("BetBetterConnection");
        }
        public IEnumerable<Account>? GetAccountAll()
        {
            List<Account>? foundAccounts;
            Account readAccount;
            //
            string queryString = "SELECT * FROM Account";
            using (SqlConnection con = new(_connectionString))
            using (SqlCommand readCommand = new(queryString, con))
            {
                con.Open();
                // Execute read
                SqlDataReader accountReader = readCommand.ExecuteReader();
                // Collect data
                foundAccounts = [];
                while (accountReader.Read())
                {
                    readAccount = GetAccountFromReader(accountReader);
                    foundAccounts.Add(readAccount);
                }
            }
            return foundAccounts;
        }

        public Account? GetAccountByEmail(string targetEmail)
        {

            Account foundAccount;

            string queryString = "Select * from Account where email = @email";
            using (SqlConnection con = new(_connectionString))
            using (SqlCommand readCommand = new(queryString, con))
            {
                //Prepare SQL
                SqlParameter emailParameter = new("@email", targetEmail);
                readCommand.Parameters.Add(emailParameter);

                con.Open();

                //Execute read
                SqlDataReader accountReader = readCommand.ExecuteReader();
                foundAccount = new Account();

                if (accountReader.Read())
                {
                    foundAccount = GetAccountFromReader(accountReader);
                }
            }
            return foundAccount;
        }

        public Account? GetAccountById(int targetId)
        {
            Account foundAccount;

            string queryString = "Select * from Account where id = @id";
            using (SqlConnection con = new(_connectionString))
            using (SqlCommand readCommand = new(queryString, con))
            {
                //Prepare SQL
                SqlParameter idParameter = new("@id", targetId);
                readCommand.Parameters.Add(idParameter);

                con.Open();

                //Execute read
                SqlDataReader accountReader = readCommand.ExecuteReader();
                foundAccount = new Account();

                if (accountReader.Read())
                {
                    foundAccount = GetAccountFromReader(accountReader);
                }
            }
            return foundAccount;
        }

        private Account GetAccountFromReader(SqlDataReader accountReader)
        {
            Account foundAccount;
            int tempId;
            string tempFirstname;
            string tempLastname;
            string tempEmail;
            int tempPhone;
            DateOnly tempDateOfBirth;
            string tempRole;
            double tempBalance;

            // Fetch values
            tempId = accountReader.GetInt32(accountReader.GetOrdinal("id"));
            tempFirstname = accountReader.GetString(accountReader.GetOrdinal("firstname"));
            tempLastname = accountReader.GetString(accountReader.GetOrdinal("lastname"));
            tempEmail = accountReader.GetString(accountReader.GetOrdinal("email"));
            tempPhone = accountReader.GetInt32(accountReader.GetOrdinal("phone"));
            tempDateOfBirth = DateOnly.FromDateTime(accountReader.GetDateTime(accountReader.GetOrdinal("dateOfBirth")));
            tempRole = accountReader.GetString(accountReader.GetOrdinal("role"));
            tempBalance = (double)accountReader.GetDecimal(accountReader.GetOrdinal("balance"));

            // Create object
            foundAccount = new(tempId, tempFirstname, tempLastname, tempEmail, tempPhone, tempDateOfBirth, tempRole, tempBalance);

            return foundAccount;
        }
    }
}
