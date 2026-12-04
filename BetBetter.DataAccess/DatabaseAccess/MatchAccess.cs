using BetBetter.DataAccess.DatabaseAccess.Interfaces;
using BetBetter.DataAccess.Model;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;
using Dapper;

namespace BetBetter.DataAccess.DatabaseAccess
{
    public class MatchAccess : IMatchAccess
    {
        private readonly string? _connectionString;

        public MatchAccess(IConfiguration inConfig)
        {
            _connectionString = inConfig.GetConnectionString("BetBetterConnection")
                ?? throw new InvalidOperationException("Connectionstring mangler");
        }
        public IEnumerable<Match>? GetMatchesAll()
        {
            using (SqlConnection con = new(_connectionString))
            {
                string queryString = "SELECT * FROM Match";
                return con.Query<Match>(queryString).ToList();

            }
        }

        public Match? GetMatchById(int targetId)
        {
            using (SqlConnection con = new(_connectionString))
            {
                string queryString = "Select * from Match where id = @id";
                return con.Query<Match>(queryString, new { id = targetId }).FirstOrDefault();
            }
        }
    }
}
