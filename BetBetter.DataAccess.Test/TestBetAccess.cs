using System;
using System.Collections.Generic;
using System.Text;
using BetBetter.DataAccess.DatabaseAccess;
using Microsoft.Extensions.Configuration;
using BetBetter.DataAccess.Model;

namespace BetBetter.DataAccess.Test
{
    public class TestBetAccess
    {
        private readonly IConfiguration _inConfig;
        private readonly BetAccess _betAccess;

        public TestBetAccess()
        {
            _inConfig = ConfigurationHelper.GetIConfigurationRoot();
            _betAccess = new BetAccess(_inConfig);
        }

        [Fact]
        public async Task CreateBet_ValidBet_ReturnsId()
        {
            // Arrange
            int accountId = 1;
            int matchId = 1;
            decimal amount = 10.00m;
            decimal oddsAtPlacement = 3.20m;
            string selection = "1";

            Bet newBet = new(accountId, matchId, amount, oddsAtPlacement, selection);

            // Act
            int betId = await _betAccess.CreateBetAsync(newBet);

            // Assert
            Assert.True(betId > 0);
        }

        [Fact]
        public async Task CreateBet_ChangedOdds_ThrowsException()
        {
            // Arrange
            int accountId = 1;
            int matchId = 1;
            decimal amount = 10.00m;
            decimal oddsAtPlacement = 2.50m;
            string selection = "1";

            Bet newBet = new(accountId, matchId, amount, oddsAtPlacement, selection);

            // Act & Assert
            InvalidOperationException exception =
                await Assert.ThrowsAsync<InvalidOperationException>(() =>
                    _betAccess.CreateBetAsync(newBet));

            Assert.Equal(
                "Oddset er ændret. Accepter det nye odds og prøv igen",
                exception.Message);
        }

    }
}