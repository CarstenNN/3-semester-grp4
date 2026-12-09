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
        public async Task<bool> JoinBettingGroupAsync(int accountId, int bettingGroupId)
        {
            using (SqlConnection con = new(_connectionString))
            {
                await con.OpenAsync();

                // Gøres optimistsk, da vi lader logik løse problemet, hvis det sker. Gøres med vores betingede update
                using (SqlTransaction transaction = con.BeginTransaction())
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

                        // Reserverer pladsen i gruppen og tæller count op
                        int reserved = con.Execute(
                        "UPDATE BettingGroup " +
                        "SET membersCount = membersCount + 1 " +
                        "WHERE id = @bettingGroupId AND membersCount < maxMembers",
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

                        await transaction.CommitAsync();
                        return true;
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
                            "SET membersCount = membersCount - 1 " +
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
