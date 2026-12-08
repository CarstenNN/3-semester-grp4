using BetBetter.DataAccess.DatabaseAccess.Interfaces;
using BetBetter.DataAccess.Model;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;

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
                //string queryString = "SELECT * FROM Match";
                string queryString = @"
                    SELECT m.*,
                           t1.teamname AS HomeTeam,
                           t2.teamname AS AwayTeam
                    FROM [Match] m
                    INNER JOIN Team t1 ON m.team1Id = t1.id
                    INNER JOIN Team t2 ON m.team2Id = t2.id";
                return con.Query<Match>(queryString).ToList();

            }
        }

        public Match? GetMatchById(int targetId)
        {
            using (SqlConnection con = new(_connectionString))
            {
                //string queryString = "Select * from Match where id = @id";
                string queryString = @"
                    SELECT m.*,
                           t1.teamname AS HomeTeam,
                           t2.teamname AS AwayTeam
                    FROM [Match] m
                    INNER JOIN Team t1 ON m.team1Id = t1.id
                    INNER JOIN Team t2 ON m.team2Id = t2.id
                    WHERE m.id = @id";
                return con.Query<Match>(queryString, new { id = targetId }).FirstOrDefault();
            }
        }

        public bool UpdateMatch(Match matchToUpdate)
        {
            using SqlConnection con = new(_connectionString);
            int rowsAffected = con.Execute(
                "UPDATE [Match] " +
                "SET team1Id = @Team1Id, team2Id = @Team2Id, kickoff = @Kickoff, " +
                "odds1 = @Odds1, oddsx = @OddsX, odds2 = @Odds2, finalresult = @FinalResult " +
                "WHERE id = @Id", matchToUpdate);
            return rowsAffected == 1;
        }
    }
}