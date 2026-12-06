using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Dapper;
using BetBetter.DataAccess.DatabaseAccess.Interfaces;

namespace BetBetter.DataAccess.DatabaseAccess
{
    public class MembershipAccess : IMembershipAccess
    {
        private readonly string? _connectionString;

        public MembershipAccess(IConfiguration inConfig)
        {
            _connectionString = inConfig.GetConnectionString("BetBetterConnection");
        }
        public bool JoinBettingGroup(int accountId, int bettingGroupId)
        {
            using (SqlConnection con = new(_connectionString))
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        // Tjekker om bettinggruppen findes, og COUNT(*) tæller antallet af accounts i bettinggruppen, hvis den findes. Hvis den ikke findes, returneres 0.
                        int groupExists = con.QueryFirstOrDefault<int>(
                            "SELECT COUNT(*) " +
                            "FROM BettingGroup " +
                            "WHERE id = @bettingGroupId", new { bettingGroupId }, transaction);

                        if (groupExists == 0)
                        {
                            transaction.Commit();
                            return false;
                        }

                        // Tjekker om account allerede er medlem af en bettinggruppe
                        int? currentGroupId = con.QueryFirstOrDefault<int?>(
                            "SELECT bettingGroupId " +
                            "FROM Account " +
                            "WHERE id = @accountId", new { accountId }, transaction);

                        // Tjekker om account findes
                        int accountExists = con.QueryFirstOrDefault<int>(
                            "SELECT COUNT(*) " +
                            "FROM Account " +
                            "WHERE id = @accountId", new { accountId }, transaction);

                        if (accountExists == 0 || accountExists > 1)
                        {
                            // Accounten findes ikke
                            transaction.Commit();
                            return false;
                        }
                        if (currentGroupId != null)
                        {
                            // Accounten er allerede medlem af en bettinggruppe
                            transaction.Commit();
                            return false;
                        }

                        // Accounten findes og er ikke medlem af en bettinggruppe, så vi kan komme videre


                        // Tjekker hvor mange medlemmer der allerede er i bettinggruppen
                        int currentMembers = con.QueryFirstOrDefault<int>(
                            "SELECT COUNT(*) " +
                            "FROM Account " +
                            "WHERE bettingGroupId = @bettingGroupId", new { bettingGroupId }, transaction);

                        // Hvis gruppen er fyldt, kan vi ikke tilføje accounten
                        if (currentMembers >= BetBetter.DataAccess.Model.BettingGroup.MaximumGroupMembers)
                        {
                            transaction.Commit();
                            return false;
                        }
                        // Opdaterer accountens bettingGroupId, hvis der er plads i gruppen
                        int rowsAffected = con.Execute(
                            "UPDATE Account " +
                            "SET bettingGroupId = @bettingGroupId " +
                            "WHERE id = @accountId AND bettingGroupId IS NULL", new { accountId, bettingGroupId }, transaction);

                        transaction.Commit();

                        // Returnerer true, hvis opdateringen lykkedes (dvs. en række blev påvirket)
                        return rowsAffected == 1;
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }

                }
            }
        }

        public void LeaveBettingGroup(int accountId)
        {
            using (SqlConnection con = new(_connectionString))
            {
                con.Open();

                // Sætter bettingGroupId til null på account, så account ikke er en del af gruppen
                int rowsAffected = con.Execute(
                    "UPDATE Account " +
                    "SET bettingGroupId = NULL " +
                    "WHERE id = @accountId AND bettingGroupId IS NOT NULL", new { accountId });

                // Hvis ingen rækker er ændret, så er account ikke blevet opdateret
                if (rowsAffected == 0)
                {
                    throw new ArgumentException("Account not found or not a member of any betting group.");
                }
            }
        }
    }
}
