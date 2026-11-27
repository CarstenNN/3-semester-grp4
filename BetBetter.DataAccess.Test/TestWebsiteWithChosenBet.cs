using BetBetter.DataAccess.DatabaseAccess;
using BetBetter.DataAccess.Model;
using Microsoft.Extensions.Configuration;

namespace BetBetter.DataAccess.Test
{
    public class TestWebsiteWithChosenBet
    {
        [Fact]
        public void TestPlaceBet()
        {
            const int accountId = 1;
            const int matchId = 1;
            const decimal betAmount = 10.00m;

            IConfiguration configuration = ConfigurationHelper.GetIConfigurationRoot();
            AccountAccess accountAccess = new(configuration);
            BetAccess betAccess = new(configuration);

            Account? accountBeforeBet = accountAccess.GetAccountById(accountId);
            Assert.NotNull(accountBeforeBet);
            Assert.Equal(100.00m, accountBeforeBet.Balance);

            Bet chosenBet = new(accountId, matchId, betAmount, 0m, "1");
            int betId = betAccess.CreateBet(chosenBet);

            Account? accountAfterBet = accountAccess.GetAccountById(accountId);
            Assert.True(betId > 0);
            Assert.NotNull(accountAfterBet);
            Assert.Equal(90.00m, accountAfterBet.Balance);
        }
    }
}
