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
    public class BettingGroupAccess : IBettingGroupAccess
    {

        private readonly string? _connectionString;

        public BettingGroupAccess(IConfiguration inConfig)
        {
            _connectionString = inConfig.GetConnectionString("BetBetterConnection");
        }

        public int AddBettingGroup(BettingGroup bettingGroup)
        {
            using (SqlConnection con = new(_connectionString))
            {
                int newId = con.QuerySingle<int>(
            "INSERT INTO BettingGroup (groupName, maxMembers) " +
            "OUTPUT INSERTED.id " +
            "VALUES (@GroupName, @MaxMembers)",
            bettingGroup);

                return newId;
            }
        }

        public bool DeleteBettingGroupById(int id)
        {
            using (SqlConnection con = new(_connectionString))
            {
                string queryString = "DELETE FROM BettingGroup WHERE id = @id";
                var rowsAffected = con.Execute(queryString, new { id });
                return rowsAffected == 1;
            }
        }

        public IEnumerable<BettingGroup> GetBettingGroupAll()
        {
            using (SqlConnection con = new(_connectionString))
            {
                string queryString = "SELECT BettingGroup.*, " +
                    "(SELECT COUNT(*) FROM Account WHERE bettingGroupId = BettingGroup.id) AS CurrentMembers " +
                    "FROM BettingGroup";
                return con.Query<BettingGroup>(queryString).ToList();

            }
        }

        public BettingGroup? GetBettingGroupById(int targetId)
        {
            using (SqlConnection con = new(_connectionString))
            {
                string queryString = "SELECT BettingGroup.*, " +
                    "(SELECT COUNT(*) FROM Account WHERE bettingGroupId = BettingGroup.id) AS CurrentMembers " +
                    "FROM BettingGroup WHERE id = @id";
                return con.Query<BettingGroup>(queryString, new { id = targetId }).FirstOrDefault();
            }
        }

        public BettingGroup? GetBettingGroupByName(string targetGroupName)
        {
            using (SqlConnection con = new(_connectionString))
            {
                string queryString = "SELECT BettingGroup.*, " +
                    "(SELECT COUNT(*) FROM Account WHERE bettingGroupId = BettingGroup.id) AS CurrentMembers " +
                    "FROM BettingGroup WHERE groupname = @groupname";
                return con.Query<BettingGroup>(queryString, new { groupname = targetGroupName }).FirstOrDefault();
            }
        }
    }
}
