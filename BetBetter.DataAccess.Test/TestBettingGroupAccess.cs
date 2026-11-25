using BetBetter.DataAccess.DatabaseAccess;
using BetBetter.DataAccess.Model;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BetBetter.DataAccess.Test
{
    public class TestBettingGroupAccess
    {
        private readonly IConfiguration _inConfig;
        private readonly BettingGroupAccess _bettingGroupAccess;

        public TestBettingGroupAccess()
        {
            _inConfig = ConfigurationHelper.GetIConfigurationRoot();
            _bettingGroupAccess = new(_inConfig);
        }

        [Fact]
        public void TryConnect_Test()
        {
            //Arrange
            TryConnect try1 = new();
            IConfigurationRoot configRoot = ConfigurationHelper.GetIConfigurationRoot();
            string? connectionString = configRoot.GetConnectionString("BetBetterConnection");

            //Act
            List<ConnectionState>? connStates = try1.TryConnection(connectionString);

            //Assert
            Assert.NotNull(connStates);
        }

        [Fact]
        public void GetBettingGroupAll_Test()
        {
            //Arrange
            bool anyBettingGroups = false;

            //Act
            IEnumerable<BettingGroup>? foundBettingGroups = _bettingGroupAccess.GetBettingGroupAll();
            if (foundBettingGroups is not null && foundBettingGroups.Any())
            {
                anyBettingGroups = true;
            }

            //Assert
            Assert.True(anyBettingGroups);
        }

        [Fact]
        public void GetBettingGroupById_Test()
        {
            //Arrange
            int targetId = 1;

            //Act
            BettingGroup? foundBettingGroup = _bettingGroupAccess.GetBettingGroupById(targetId);

            //Assert
            Assert.NotNull(foundBettingGroup);
            Assert.Equal("The Champions", foundBettingGroup.GroupName);
        }
       
        [Fact]
        public void GetBettingGroupByName_Test()
        {
            //Arrange
            string targetGroupName = "The Champions";

            //Act
            BettingGroup? foundBettingGroup = _bettingGroupAccess.GetBettingGroupByName(targetGroupName);

            //Assert
            Assert.NotNull(foundBettingGroup);
            Assert.Equal(targetGroupName, foundBettingGroup.GroupName);
        }
    }
}
