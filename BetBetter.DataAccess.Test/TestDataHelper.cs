using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace BetBetter.DataAccess.Test
{
    internal class TestDataHelper
    {
        // Dette er en hjælpeklasse der sikre vores tests kan køres om og om igen,
        // Lavet med hjælp fra ChatGPT
        private readonly string _connectionString;

        public TestDataHelper(IConfiguration inConfig)
        {
            _connectionString = inConfig
                .GetConnectionString("BetBetterConnection")
                ?? throw new InvalidOperationException(
                    "Connectionstring mangler");
        }

        // sætter balance på accountID til given værdi.
        public async Task ResetAccountBalanceAsync(
            int accountId, decimal balance)
        {
            using (SqlConnection con = new(_connectionString))
            {
                await con.OpenAsync();

                string query = "UPDATE Account " +
                    "SET balance = @balance " +
                    "WHERE id = @accountId";

                using (SqlCommand cmd = new(query, con))
                {
                    cmd.Parameters.AddWithValue("@balance", balance);
                    cmd.Parameters.AddWithValue("@accountId", accountId);

                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }

        // Sætter Kick-off og odds1(bruges i test) på matchID til givne værdier.
        public async Task ResetMatchAsync(
            int matchId, DateTime kickoff, decimal odds1)
        {
            using (SqlConnection con = new(_connectionString))
            {
                await con.OpenAsync();

                string query = "UPDATE [Match] " +
                    "SET kickoff = @kickoff, odds1 = @odds1 " +
                    "WHERE id = @matchId";

                using (SqlCommand cmd = new(query, con))
                {
                    cmd.Parameters.AddWithValue("@kickoff", kickoff);
                    cmd.Parameters.AddWithValue("@odds1", odds1);
                    cmd.Parameters.AddWithValue("@matchId", matchId);

                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }

        // Fjerner bettingGroupId fra Account og opdatere membersCount.
        // SET XACT_ABORT ON; sikre at transaktionen afsluttes og rulles tilbage ved fejl.
        // Lavet med h Chat-GPT.
        public async Task ResetMembershipAsync(int accountId)
        {
            using (SqlConnection con = new(_connectionString))
            {
                await con.OpenAsync();

                string query = @"
                    SET XACT_ABORT ON;
                    BEGIN TRANSACTION;

                    DECLARE @groupId INT;

                    SELECT @groupId = bettingGroupId
                    FROM Account
                    WHERE id = @accountId;

                    UPDATE Account
                    SET bettingGroupId = NULL
                    WHERE id = @accountId;

                    UPDATE BettingGroup
                    SET membersCount = (
                        SELECT COUNT(*)
                        FROM Account
                        WHERE bettingGroupId = @groupId
                    )
                    WHERE id = @groupId;

                    COMMIT TRANSACTION;";

                using (SqlCommand cmd = new(query, con))
                {
                    cmd.Parameters.AddWithValue("@accountId", accountId);

                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }
    }
}