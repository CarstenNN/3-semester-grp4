using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using Dapper;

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

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        // Finder maksimalt antal medlemmer for bettinggruppen
                        int? maxMembers = con.QueryFirstOrDefault<int?>(
                            "SELECT maxMembers " +
                            "FROM BettingGroup with (UPDLOCK, HOLDLOCK) " +
                            "WHERE id = @bettingGroupId", new { bettingGroupId }, transaction);

                        if (maxMembers == null)
                        {
                            transaction.Commit();
                            return false;
                        }
                        // Tjekker om account allerede er medlem af en bettinggruppe
                        int? currentGroupId = con.QueryFirstOrDefault<int?>(
                            "SELECT bettingGroupId " +
                            "FROM Account with (UPDLOCK, HOLDLOCK) " +
                            "WHERE id = @accountId", new { accountId }, transaction);

                        int accountExists = con.QueryFirstOrDefault<int>(
                            "SELECT COUNT(*) " +
                            "FROM Account " +
                            "WHERE id = @accountId", new { accountId }, transaction);
                        if (accountExists == 0)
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

                        // Accounten findes og er ikke medlem af en bettinggruppe


                        // Tjekker hvor mange medlemmer der allerede er i bettinggruppen
                        int currentMembers = con.QueryFirstOrDefault<int>(
                            "SELECT COUNT(*) " +
                            "FROM Account " +
                            "WHERE bettingGroupId = @bettingGroupId", new { bettingGroupId }, transaction);

                        if (currentMembers >= maxMembers)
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

                int rowsAffected = con.Execute(
                    "UPDATE Account " +
                    "SET bettingGroupId = NULL " +
                    "WHERE id = @accountId AND bettingGroupId IS NOT NULL", new { accountId });

                if(rowsAffected == 0)
                {
                    throw new ArgumentException("Account not found or not a member of any betting group.");
                }
            }
        }
    }
}
