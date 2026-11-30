using BetBetter.DataAccess.DatabaseAccess.Interfaces;
using BetBetter.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;


namespace BetBetter.DataAccess.DatabaseAccess
{
    public class TransactionAccess : ITransactionAccess
    {
        private readonly string _connectionString;

        public TransactionAccess(IConfiguration inConfig)
        {
            _connectionString = inConfig.GetConnectionString("BetBetterConnection")
                ?? throw new InvalidOperationException("ConnectionString");
        }

        public int Deposit(Transaction newTransaction)
        {
            // Input validation

            if (newTransaction == null) 
                throw new ArgumentNullException(nameof(newTransaction));

            if (newTransaction.Amount <= 0) 
                throw new ArgumentException("Beløbet skal være over 0");

            // Tjekker om den indtastede værdi, newTransaction.Amount, stemmer overens med en afrundet værdi af newTransaction.
            // Dette sikre at vores brugere ikke forsøger at indsætte beløb med 3 eller flere decimaler.
            // Tal med 3 eller flere decimaler afrundes til nærmeste tal på andet decimal. 1 eller færre erstatter manglende decimal med 0.
            if (decimal.Round(newTransaction.Amount, 2)
                != newTransaction.Amount) throw new ArgumentException("Maksimalt to decimaler");

            if (newTransaction.Type != Transaction.TransactionType.Deposit)
                throw new ArgumentException("Ugyldig TransaktionsType");

            using (SqlConnection con = new(_connectionString))
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        // Opdaterer balance på den specifikke Account.
                        string balanceQuery = @"
                            UPDATE Account SET balance = balance + @amount
                            WHERE id = @accountId";

                        using (SqlCommand balanceCommand = new(balanceQuery, con, transaction))
                        {
                            balanceCommand.Parameters.AddWithValue("@accountId", newTransaction.AccountId);

                            balanceCommand.Parameters.AddWithValue("@amount", newTransaction.Amount);

                            int rowsAffected = balanceCommand.ExecuteNonQuery();

                            if (rowsAffected != 1) throw new InvalidOperationException("Kontoen eksistere ikke");

                            //// Temporary exception for rollback testing
                            //throw new InvalidOperationException("Simuleret fejl til rollback-test");
                        }

                        // Persisterer transaktionen i transaction-tabellen
                        string insertQuery = @"
                            INSERT INTO [Transaction] (accountId, amount, transactionType)
                            OUTPUT INSERTED.id
                            VALUES (@accountId, @amount, @transactionType)";

                        int transactionId;

                        using (SqlCommand insertCommand = new(insertQuery, con, transaction))
                        {
                            insertCommand.Parameters.AddWithValue("@accountId", newTransaction.AccountId);

                            insertCommand.Parameters.AddWithValue("@amount", newTransaction.Amount);

                            insertCommand.Parameters.AddWithValue("@transactionType", newTransaction.Type.ToString().ToUpperInvariant());

                            transactionId = Convert.ToInt32(insertCommand.ExecuteScalar());
                        }

                        transaction.Commit();

                        return transactionId;

                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public int Withdraw(Transaction newTransaction)
        {
            // Validate input
            if (newTransaction == null)
                throw new ArgumentNullException(nameof(newTransaction));

            if (newTransaction.Amount <= 0)
                throw new ArgumentException("Beløbet skal være over 0");

            if (decimal.Round(newTransaction.Amount, 2)
                != newTransaction.Amount)
                throw new ArgumentException("Maksimalt to decimaler");

            if (newTransaction.Type != Transaction.TransactionType.Withdraw)
                throw new ArgumentException("Ugyldig transaktionstype");

            using (SqlConnection con = new(_connectionString))
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        // Update account balance
                        string balanceQuery = @"
                            UPDATE Account
                            SET balance = balance - @amount
                            WHERE id = @accountId
                            AND balance >= @amount";

                        using (SqlCommand balanceCommand = new(balanceQuery, con, transaction))
                        {
                            balanceCommand.Parameters.AddWithValue("@accountId", newTransaction.AccountId);

                            balanceCommand.Parameters.AddWithValue("@amount", newTransaction.Amount);

                            int rowsAffected = balanceCommand.ExecuteNonQuery();

                            if (rowsAffected != 1) throw new InvalidOperationException("Utilstrækkelig saldo eller kontoen eksisterer ikke");
                        }

                        // Insert transaction
                        string insertQuery = @"
                            INSERT INTO [Transaction]
                            (accountId, amount, transactionType)
                            OUTPUT INSERTED.id
                            VALUES (@accountId, @amount, @transactionType)";

                        int transactionId;

                        using (SqlCommand insertCommand = new(insertQuery, con, transaction))
                        {
                            insertCommand.Parameters.AddWithValue("@accountId", newTransaction.AccountId);

                            insertCommand.Parameters.AddWithValue("@amount", newTransaction.Amount);

                            insertCommand.Parameters.AddWithValue("@transactionType", newTransaction.Type.ToString().ToUpperInvariant());

                            transactionId = Convert.ToInt32(insertCommand.ExecuteScalar());
                        }

                        transaction.Commit();

                        return transactionId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
