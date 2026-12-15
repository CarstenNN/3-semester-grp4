using BetBetter.DataAccess.DatabaseAccess;
using BetBetter.DataAccess.Model;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.DataAccess.Test
{
    public class TestMembership
    {
        private readonly IConfiguration _inConfig;
        private readonly MembershipAccess _membershipAccess;
        private readonly AccountAccess _accountAccess;
      


        public TestMembership()
        {
            _inConfig = ConfigurationHelper.GetIConfigurationRoot();
            _membershipAccess = new(_inConfig);
            _accountAccess = new(_inConfig);

        }

        [Fact]
        public async Task JoinBettingGroup_Test()
        {
            // Arrange
            int accountId = 1;
            int bettingGroupId = 1007;

            // Act
            await _membershipAccess.JoinBettingGroupAsync(accountId, bettingGroupId);
            Account? foundAccount = _accountAccess.GetAccountById(accountId);

            // Assert
            Assert.NotNull(foundAccount);
            Assert.Equal(bettingGroupId, foundAccount.BettingGroupId);
        }

        [Fact]
        public async Task LeaveBettingGroup_Test()
        {
            // Arrange
            int accountId = 1;
            await _membershipAccess.JoinBettingGroupAsync(accountId, 1);

            // Act
            _membershipAccess.LeaveBettingGroup(accountId);
            Account? foundAccount = _accountAccess.GetAccountById(accountId);

            // Assert
            Assert.NotNull(foundAccount);
            Assert.Null(foundAccount.BettingGroupId);
        }
    }
}

