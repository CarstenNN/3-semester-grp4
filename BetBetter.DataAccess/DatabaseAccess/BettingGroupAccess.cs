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
            _connectionString = inConfig.GetConnectionString("BetBetterConnection")
                ?? throw new InvalidOperationException("Connectionstring mangler");
        }

        public int CreateBettingGroup(BettingGroup bettingGroup)
        {
            using (SqlConnection con = new(_connectionString))
            {
                int newId = con.QuerySingle<int>(
            "INSERT INTO BettingGroup (groupName, maxMembers, memberCount) " +
            "OUTPUT INSERTED.id " +
            "VALUES (@GroupName, @MaxMembers, 0)",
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
                string queryString = "SELECT * FROM BettingGroup";
                return con.Query<BettingGroup>(queryString).ToList();

            }
        }

        public BettingGroup? GetBettingGroupById(int targetId)
        {
            using (SqlConnection con = new(_connectionString))
            {
                string queryString = "Select * from BettingGroup where id = @id";
                return con.Query<BettingGroup>(queryString, new { id = targetId }).FirstOrDefault();
            }
        }

        public BettingGroup? GetBettingGroupByName(string targetGroupName)
        {
            using (SqlConnection con = new(_connectionString))
            {
                string queryString = "Select * from BettingGroup where groupname = @groupname";
                return con.Query<BettingGroup>(queryString, new { groupname = targetGroupName }).FirstOrDefault();
            }
        }
    }
}
