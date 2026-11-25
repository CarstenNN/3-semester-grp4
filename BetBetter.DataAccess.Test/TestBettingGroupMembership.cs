using BetBetter.DataAccess.DatabaseAccess;
using BetBetter.DataAccess.Model;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.DataAccess.Test
{
    public class TestBettingGroupMembership
    {
        private readonly IConfiguration _inConfig;
        private readonly AccountAccess _accountAccess;
        private readonly BettingGroupAccess _bettingGroupAccess;


        public TestBettingGroupMembership()
        {
            _inConfig = ConfigurationHelper.GetIConfigurationRoot();
            _accountAccess = new(_inConfig);
            _bettingGroupAccess = new(_inConfig);
        }

        [Fact]
        public void JoinBettingGroup_Test()
        {
            // Arrange
            int accountId = 1;
            int bettingGroupId = 1;

            // Act
            _bettingGroupAccess.JoinBettingGroup(accountId, bettingGroupId);
            Account? foundAccount = _accountAccess.GetAccountById(accountId);

            // Assert
            Assert.NotNull(foundAccount);
            Assert.Equal(bettingGroupId, foundAccount.BettingGroupId);
        }

        [Fact]
        public void LeaveBettingGroup_Test()
        {
            // Arrange
            int accountId = 1;
            _bettingGroupAccess.JoinBettingGroup(accountId, 1);

            // Act
            _bettingGroupAccess.LeaveBettingGroup(accountId);
            Account? foundAccount = _accountAccess.GetAccountById(accountId);

            // Assert
            Assert.NotNull(foundAccount);
            Assert.Null(foundAccount.BettingGroupId);
        }
    }
}

