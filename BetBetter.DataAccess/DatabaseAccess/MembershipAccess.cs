using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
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
            _connectionString = inConfig.GetConnectionString("BetBetterConnection")
                ?? throw new InvalidOperationException("Connectionstring mangler");
        }
        public bool JoinBettingGroup(int accountId, int bettingGroupId)
        {
            using (SqlConnection con = new(_connectionString))
            {
                con.Open();

                while (true)
                {
                    using (SqlTransaction transaction = con.BeginTransaction(System.Data.IsolationLevel.RepeatableRead))
                    {
                        try
                        {
                            // Tjekker om account findes
                            int accountExists = con.QueryFirstOrDefault<int>(
                                "SELECT COUNT(*) " +
                                "FROM Account " +
                                "WHERE id = @accountId", new { accountId }, transaction);

                            // Tjekker om account allerede er medlem af en bettinggruppe
                            int? currentGroupId = con.QueryFirstOrDefault<int?>(
                                "SELECT bettingGroupId " +
                                "FROM Account " +
                                "WHERE id = @accountId", new { accountId }, transaction);

                            if (accountExists != 1)
                            {
                                // Accounten findes ikke
                                transaction.Rollback();
                                return false;
                            }
                            if (currentGroupId != null)
                            {
                                // Accounten er allerede medlem af en bettinggruppe
                                transaction.Rollback();
                                return false;
                            }

                            // Accounten findes og er ikke medlem af en bettinggruppe, så vi kan komme videre


                            //// Finder maksimalt antal medlemmer for bettinggruppen
                            //int? maxMembers = con.QueryFirstOrDefault<int?>(
                            //    "SELECT maxMembers " +
                            //    "FROM BettingGroup " +
                            //    "WHERE id = @bettingGroupId", new { bettingGroupId }, transaction);

                            //// Finder antallet af medlemmer i bettinggruppen
                            //int memberCount = con.QueryFirstOrDefault<int>(
                            //    "select memberCount " +
                            //    "from BettingGroup " +
                            //    "WHERE id = @bettingGroupId", new { bettingGroupId }, transaction);

                            //if (maxMembers == null || maxMembers < 2 || memberCount >= maxMembers)
                            //{
                            //    transaction.Rollback();
                            //    return false;
                            //}

                            //// Opdaterer memberCount for bettinggruppen
                            //con.Execute(
                            //    "UPDATE BettingGroup " +
                            //    "SET memberCount = memberCount + 1 " +
                            //    "WHERE id = @bettingGroupId", new { bettingGroupId }, transaction);

                            int reserved = con.Execute(
                            "UPDATE BettingGroup " +
                            "SET memberCount = memberCount + 1 " +
                            "WHERE id = @bettingGroupId AND memberCount < maxMembers",
                            new { bettingGroupId }, transaction);

                            if (reserved != 1)
                            {
                                // Gruppen er fyldt eller findes ikke
                                transaction.Rollback();
                                return false;
                            }

                            // Opdaterer accountens bettingGroupId, hvis der er plads i gruppen
                            int rowsAffected = con.Execute(
                            "UPDATE Account " +
                            "SET bettingGroupId = @bettingGroupId " +
                            "WHERE id = @accountId AND bettingGroupId IS NULL", new { accountId, bettingGroupId }, transaction);

                            // Returnerer true, hvis opdateringen lykkedes (dvs. en række blev påvirket)
                            if (rowsAffected != 1)
                            {
                                transaction.Rollback();
                                return false;
                            }

                            transaction.Commit();
                            return true;
                        }
                        catch (SqlException exception) when (exception.Number == 1205) // Deadlock
                        {
                            continue; // Prøv igen, "Here we go again"
                        }
                        catch (Exception)
                        {
                            transaction.Rollback();
                            throw;
                        }

                    }
                }
            }
        }

        public void LeaveBettingGroup(int accountId)
        {
            using (SqlConnection con = new(_connectionString))
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        // Hent bettingGroupId for account
                        int? bettingGroupId = con.QueryFirstOrDefault<int?>(
                            "SELECT bettingGroupId " +
                            "FROM Account " +
                            "WHERE id = @accountId", new { accountId }, transaction);

                        if (bettingGroupId == null)
                        {
                            throw new ArgumentException("Account is not a member of any betting group.");
                        }

                        // Opdater memberCount for bettinggruppen
                        con.Execute(
                            "UPDATE BettingGroup " +
                            "SET memberCount = memberCount - 1 " +
                            "WHERE id = @bettingGroupId", new { bettingGroupId }, transaction);

                        // Sætter bettingGroupId til null på account, så account ikke er en del af gruppen
                        int rowsAffected = con.Execute(
                            "UPDATE Account " +
                            "SET bettingGroupId = NULL " +
                            "WHERE id = @accountId AND bettingGroupId IS NOT NULL", new { accountId }, transaction);

                        if (rowsAffected == 0)
                        {
                            throw new ArgumentException("Account not found or not a member of any betting group.");
                        }

                        transaction.Commit();
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
