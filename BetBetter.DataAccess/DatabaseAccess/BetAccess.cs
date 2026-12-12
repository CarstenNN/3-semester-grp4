using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using BetBetter.DataAccess.DatabaseAccess.Interfaces;
using BetBetter.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace BetBetter.DataAccess.DatabaseAccess
{
    public class BetAccess : IBetAccess
    {
        private readonly string _connectionString;

        public BetAccess(IConfiguration inConfig)
        {
            _connectionString = inConfig.GetConnectionString("BetBetterConnection")
                ?? throw new InvalidOperationException("Connectionstring mangler");
        }

        public async Task<int> CreateBetAsync(Bet newBet)
        {
            // Validate user input
            if (newBet == null)
                throw new ArgumentNullException(nameof(newBet));

            if (newBet.Amount <= 0)
                throw new ArgumentException("Indsatsen skal være over 0");

            if (newBet.OddsAtPlacement <= 1)
                throw new ArgumentException("Ugyldigt odds");

            if (newBet.Selection != "1" &&
                newBet.Selection != "X" &&
                newBet.Selection != "2")
                throw new ArgumentException("Ugyldigt valg");

            using (SqlConnection con = new(_connectionString))
            {
                await con.OpenAsync();

                using (SqlTransaction transaction = (SqlTransaction) 
                    await con.BeginTransactionAsync(IsolationLevel.ReadCommitted))
                {
                    try
                    {
                        // Find match and selected odds
                        string matchQuery = @"
                            SELECT kickoff, odds1, oddsx, odds2
                            FROM [Match] WHERE id = @matchId";

                        decimal selectedOdds;

                        using (SqlCommand matchCommand = 
                            new(matchQuery, con, transaction))
                        {
                            matchCommand.Parameters.AddWithValue("@matchId", newBet.MatchId);

                            using (SqlDataReader reader = await matchCommand.ExecuteReaderAsync())
                            {
                                if (!await reader.ReadAsync())
                                    throw new InvalidOperationException("Kampen findes ikke");

                                DateTime kickoff = reader.GetDateTime(0);

                                if (kickoff <= DateTime.Now)
                                    throw new InvalidOperationException("Kampen er allerede startet");

                                selectedOdds = newBet.Selection switch
                                {
                                    "1" => reader.GetDecimal(1),
                                    "X" => reader.GetDecimal(2),
                                    "2" => reader.GetDecimal(3),
                                    _ => throw new ArgumentException("Ugyldigt valg")
                                };
                            }
                        }

                        if (selectedOdds <= 1)
                            throw new InvalidOperationException("Ugyldigt odds på kampen");

                        if (newBet.OddsAtPlacement != selectedOdds)
                            throw new InvalidOperationException("Oddset er ændret. Accepter det nye odds og prøv igen");

                        // Deduct balance only if sufficient
                        string balanceQuery = @"
                            UPDATE Account
                            SET balance = balance - @amount
                            WHERE id = @accountId
                            AND balance >= @amount";

                        using (SqlCommand balanceCommand = new(balanceQuery, con, transaction))
                        {
                            balanceCommand.Parameters.AddWithValue("@amount", newBet.Amount);

                            balanceCommand.Parameters.AddWithValue("@accountId", newBet.AccountId);

                            int rowsAffected = await balanceCommand.ExecuteNonQueryAsync();

                            if (rowsAffected != 1)
                                throw new InvalidOperationException("Konto findes ikke eller saldo er for lav");
                        }

                        // Insert bet
                        
                        // throw new InvalidOperationException("Simuleret fejl ved oprettelse af bet");
                        string insertQuery = @"
                            INSERT INTO Bet (accountId, matchId, amount, oddsAtPlacement, selection)
                            OUTPUT INSERTED.id
                            VALUES (@accountId, @matchId, @amount, @odds, @selection)";

                        int betId;

                        using (SqlCommand insertCommand = new(insertQuery, con, transaction))
                        {
                            insertCommand.Parameters.AddWithValue("@accountId", newBet.AccountId);

                            insertCommand.Parameters.AddWithValue("@matchId", newBet.MatchId);

                            insertCommand.Parameters.AddWithValue("@amount", newBet.Amount);

                            insertCommand.Parameters.AddWithValue("@odds", selectedOdds);

                            insertCommand.Parameters.AddWithValue("@selection", newBet.Selection);

                            betId = Convert.ToInt32(await insertCommand.ExecuteScalarAsync());
                        }

                        await transaction.CommitAsync();
                        return betId;
                    }
                    catch
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                }
            }
        }
    }
}