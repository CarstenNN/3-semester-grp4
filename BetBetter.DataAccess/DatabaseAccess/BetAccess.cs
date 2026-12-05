using System;
using System.Collections.Generic;
using System.Text;
using BetBetter.DataAccess.DatabaseAccess.Interfaces;
using BetBetter.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Dapper;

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

        public int CreateBet(Bet newBet)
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

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        // Find kampens starttid
                        DateTime? kickoff = con.QueryFirstOrDefault<DateTime?>(
                            "SELECT kickoff " +
                            "FROM [Match] " +
                            "WHERE id = @MatchId", new { newBet.MatchId }, transaction) ?? throw new InvalidOperationException("Kampen findes ikke");
                        
                        if (kickoff <= DateTime.Now)
                            throw new InvalidOperationException("Kampen er allerede startet");

                        // Find odds for det valgte udfald (1, X eller 2)
                        decimal? selectedOdds = con.QueryFirstOrDefault<decimal?>(
                            "SELECT CASE @Selection " +
                            "WHEN '1' THEN odds1 " +
                            "WHEN 'X' THEN oddsx " +
                            "WHEN '2' THEN odds2 END " +
                            "FROM [Match] " +
                            "WHERE id = @MatchId", new { newBet.Selection, newBet.MatchId }, transaction);

                        if (selectedOdds == null || selectedOdds <= 1)
                            throw new InvalidOperationException("Ugyldigt odds på kampen");

                        // Træk saldo, kun hvis der er penge nok
                        int rowsAffected = con.Execute(
                            "UPDATE Account " +
                            "SET balance = balance - @Amount " +
                            "WHERE id = @AccountId " +
                            "AND balance >= @Amount", new { newBet.Amount, newBet.AccountId }, transaction);

                        if (rowsAffected != 1)
                            throw new InvalidOperationException("Konto findes ikke eller saldo er for lav");

                        // Opret bet og hent det nye id
                        int betId = con.ExecuteScalar<int>(
                            "INSERT INTO Bet (accountId, matchId, amount, oddsAtPlacement, selection) " +
                            "OUTPUT INSERTED.id " +
                            "VALUES (@AccountId, @MatchId, @Amount, @Odds, @Selection)",
                            new
                            {
                                newBet.AccountId,
                                newBet.MatchId,
                                newBet.Amount,
                                Odds = selectedOdds,
                                newBet.Selection
                            }, transaction);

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