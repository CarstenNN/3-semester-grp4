using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using BetBetter.DataAccess.Model;
using Dapper;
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

        public IEnumerable<Bet> GetActiveBets(int accountId)
        {
            const string query = @"
                SELECT b.id AS Id,
                       b.accountId AS AccountId,
                       b.matchId AS MatchId,
                       b.amount AS Amount,
                       b.oddsAtPlacement AS OddsAtPlacement,
                       b.selection AS Selection,
                       m.kickoff AS Kickoff,
                       team1.teamname AS Team1Name,
                       team2.teamname AS Team2Name
                FROM Bet b
                INNER JOIN [Match] m ON m.id = b.matchId
                INNER JOIN Team team1 ON team1.id = m.team1Id
                INNER JOIN Team team2 ON team2.id = m.team2Id
                WHERE b.accountId = @accountId
                  AND m.kickoff > GETDATE()
                ORDER BY m.kickoff";

            using SqlConnection connection = new(_connectionString);
            return connection.Query<Bet>(query, new { accountId }).ToList();
        }

        public int CreateBet(Bet newBet, IsolationLevel isolationLevel = IsolationLevel.Serializable)
        {
            // Validate input
            if (newBet == null)
                throw new ArgumentNullException(nameof(newBet));

            if (newBet.Amount <= 0)
                throw new ArgumentException("Indsatsen skal være over 0");

            if (newBet.Selection != "1" &&
                newBet.Selection != "X" &&
                newBet.Selection != "2")
                throw new ArgumentException("Ugyldigt valg");

            using (SqlConnection con = new(_connectionString))
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction(isolationLevel))
                {
                    try
                    {
                        // Find match and selected odds
                        string matchQuery = @"
                            SELECT kickoff, odds1, oddsx, odds2
                            FROM [Match]
                            WHERE id = @matchId";

                        decimal selectedOdds;

                        using (SqlCommand matchCommand = new(matchQuery, con, transaction))
                        {
                            matchCommand.Parameters.AddWithValue("@matchId", newBet.MatchId);

                            using (SqlDataReader reader = matchCommand.ExecuteReader())
                            {
                                if (!reader.Read())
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

                            int rowsAffected = balanceCommand.ExecuteNonQuery();

                            if (rowsAffected != 1)
                                throw new InvalidOperationException("Konto findes ikke eller saldo er for lav");
                        }

                        // Insert bet
                        string insertQuery = @"
                            INSERT INTO Bet
                            (accountId, matchId, amount,
                             oddsAtPlacement, selection)
                            OUTPUT INSERTED.id
                            VALUES
                            (@accountId, @matchId, @amount,
                             @odds, @selection)";

                        int betId;

                        using (SqlCommand insertCommand = new(insertQuery, con, transaction))
                        {
                            insertCommand.Parameters.AddWithValue("@accountId", newBet.AccountId);

                            insertCommand.Parameters.AddWithValue("@matchId", newBet.MatchId);

                            insertCommand.Parameters.AddWithValue("@amount", newBet.Amount);

                            insertCommand.Parameters.AddWithValue("@odds", selectedOdds);

                            insertCommand.Parameters.AddWithValue("@selection", newBet.Selection);

                            betId = Convert.ToInt32(insertCommand.ExecuteScalar());
                        }

                        transaction.Commit();
                        return betId;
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