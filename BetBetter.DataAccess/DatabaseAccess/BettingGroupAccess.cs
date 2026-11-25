using BetBetter.DataAccess.Model;
using System;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Text;
using Dapper;

namespace BetBetter.DataAccess.DatabaseAccess
{
    public class BettingGroupAccess : IBettingGroupAccess
    {

        private readonly string? _connectionString;

        public BettingGroupAccess(IConfiguration inConfig)
        {
            _connectionString = inConfig.GetConnectionString("BetBetterConnection");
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

        public void JoinBettingGroup(int accountId, int bettingGroupId)
        {
            using (SqlConnection con = new(_connectionString))
            {
                string queryString = "UPDATE Account SET bettingGroupId = @bettingGroupId WHERE id = @accountId";
                con.Execute(queryString, new { bettingGroupId, accountId });
            }
        }

        public void LeaveBettingGroup(int accountId)
        {
            using (SqlConnection con = new(_connectionString))
            {
                string queryString = "UPDATE Account SET bettingGroupId = NULL WHERE id = @accountId";
                con.Execute(queryString, new { accountId });
            } 
        }
    }
}
