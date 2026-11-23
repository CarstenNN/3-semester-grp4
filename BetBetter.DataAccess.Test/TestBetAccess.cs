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
        public void CreateBet_ValidBet_ReturnsId()
        {
            // Arrange
            int accountId = 1;
            int matchId = 1;
            decimal amount = 10.00m;
            string selection = "1";

            Bet newBet = new(accountId, matchId, amount, 0m, selection);

            // Act
            int betId = _betAccess.CreateBet(newBet);

            // Assert
            Assert.True(betId > 0);
        }
    }
}