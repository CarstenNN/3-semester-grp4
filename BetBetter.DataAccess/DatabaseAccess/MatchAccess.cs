using BetBetter.DataAccess.DatabaseAccess.Interfaces;
using BetBetter.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;
//using System.Text.RegularExpressions;

namespace BetBetter.DataAccess.DatabaseAccess
{
    public class MatchAccess : IMatchAccess
    {
        private readonly string? _connectionString;

        public MatchAccess(IConfiguration inConfig)
        {
            _connectionString = inConfig.GetConnectionString("BetBetterConnection");
        }

        public Match? GetMatchById(int targetId)
        {
            Match? foundMatch = null;

            string queryString = "SELECT * FROM [Match] WHERE id = @id";

            using (SqlConnection con = new(_connectionString))
            using (SqlCommand readCommand = new(queryString, con))
            {
                //Prepare SQL
                SqlParameter idParameter = new("@id", targetId);
                readCommand.Parameters.Add(idParameter);

                con.Open();

                // Execute read
                // Her sikrer using, at SqlDataReader.Dispose() automatisk kaldes,
                // når blokken afsluttes – også hvis der opstår en exception.
                
                using (SqlDataReader matchReader = readCommand.ExecuteReader())
                { 
                    if (matchReader.Read()) 
                    {
                        foundMatch = GetMatchFromReader(matchReader);
                    }
                }
            }
            return foundMatch;
        }

        private Match GetMatchFromReader(SqlDataReader matchReader)
        {
            int tempId;
            int tempTeam1Id;
            int tempTeam2Id;
            DateTime tempKickoff;
            decimal tempOdds1;
            decimal tempOddsX;
            decimal tempOdds2;
            string tempFinalResult;

            // Fetch Values
            tempId = matchReader.GetInt32(matchReader.GetOrdinal("id"));
            tempTeam1Id = matchReader.GetInt32(matchReader.GetOrdinal("team1Id"));
            tempTeam2Id = matchReader.GetInt32(matchReader.GetOrdinal("team2Id"));
            tempKickoff = matchReader.GetDateTime(matchReader.GetOrdinal("kickoff"));
            tempOdds1 = matchReader.GetDecimal(matchReader.GetOrdinal("odds1"));
            tempOddsX = matchReader.GetDecimal(matchReader.GetOrdinal("oddsx"));
            tempOdds2 = matchReader.GetDecimal(matchReader.GetOrdinal("odds2"));

            // Denne kode bruges til at håndtere situationer, hvor kolonnen finalresult i SQL-databasen indeholder NULL.
            // På nuværende tidspunkt er finalResult sat til, not null i SQL så tjekket udnødvendigt, men nice to have hvis vi vil tillade null på et senere tidspunkt.
            int resultOrdinal = matchReader.GetOrdinal("finalresult");
            tempFinalResult = matchReader.IsDBNull(resultOrdinal)
                ? string.Empty
                : matchReader.GetString(resultOrdinal);

            // Create object
            Match foundMatch = new Match(
                tempId,
                tempTeam1Id,
                tempTeam2Id,
                tempKickoff,
                tempOdds1,
                tempOddsX,
                tempOdds2,
                tempFinalResult
            );

            return foundMatch;

        }
    }
}