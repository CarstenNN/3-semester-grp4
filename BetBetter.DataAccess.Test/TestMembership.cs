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
        private readonly TestDataHelper _testDataHelper;
      


        public TestMembership()
        {
            _inConfig = ConfigurationHelper.GetIConfigurationRoot();
            _membershipAccess = new(_inConfig);
            _accountAccess = new(_inConfig);
            _testDataHelper = new(_inConfig);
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

        [Fact]
        public async Task JoinBettingGroup_ConcurrentJoins_NoOverbooking()
        {
            // Arrange
            int accountId1 = 1;
            int accountId2 = 2;
            int bettingGroupId = 1007;

            await _testDataHelper.ResetMembershipAsync(1);
            await _testDataHelper.ResetMembershipAsync(2);

            // Act
            Task<bool> task1 = Task.Run(() =>
                _membershipAccess.JoinBettingGroupAsync(
                    accountId1, bettingGroupId));

            Task<bool> task2 = Task.Run(() =>
                _membershipAccess.JoinBettingGroupAsync(
                    accountId2, bettingGroupId));

            bool[] results = await Task.WhenAll(task1, task2);

            // Assert
            Assert.Equal(1, results.Count(result => result));
            Assert.Equal(1, results.Count(result => !result));

            Account? account1 = _accountAccess.GetAccountById(accountId1);
            Account? account2 = _accountAccess.GetAccountById(accountId2);

            Assert.NotNull(account1);
            Assert.NotNull(account2);

            if (results[0])
            {
                Assert.Equal(bettingGroupId, account1.BettingGroupId);
                Assert.Null(account2.BettingGroupId);
            }
            else
            {
                Assert.Null(account1.BettingGroupId);
                Assert.Equal(bettingGroupId, account2.BettingGroupId);
            }
        }
    }
}

