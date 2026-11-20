using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using BetBetter.DataAccess.DatabaseAccess;
using BetBetter.DataAccess.Model;
using Microsoft.Extensions.Configuration;

namespace BetBetter.DataAccess.Test
{
    public class TestBetBetterAccess
    {
        private readonly IConfiguration _inConfig;
        private readonly AccountAccess _accountAccess;

        public TestBetBetterAccess()
        {
            _inConfig = ConfigurationHelper.GetIConfigurationRoot();
            _accountAccess = new(_inConfig);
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
        public void GetAccountAll_Test()
        {
            //Arrange
            bool anyAccounts = false;

            //Act
            IEnumerable<Account>? foundAccounts = _accountAccess.GetAccountAll();
            if (foundAccounts is not null && foundAccounts.Any())
            {
                anyAccounts = true;
            }

            //Assert
            Assert.True(anyAccounts);
        }

        [Fact]
        public void GetAccountById1_Test_Firstname()
        {
            //Arrange
            int targetId = 1;

            //Act
            Account? foundAccount = _accountAccess.GetAccountById(targetId);

            //Assert
            Assert.NotNull(foundAccount);
            Assert.Equal("Mikkel", foundAccount.Firstname);
        }
        [Fact]
        public void GetAccountById2_Test_Lastname()
        {
            //Arrange
            int targetId = 2;

            //Act
            Account? foundAccount = _accountAccess.GetAccountById(targetId);

            //Assert
            Assert.NotNull(foundAccount);
            Assert.Equal("Nielsen", foundAccount.Lastname);
        }
        [Fact]
        public void GetAccountByEmailTest()
        {
            //Arrange
            string targetEmail = "jonas.larsen@example.com";

            //Act
            Account? foundAccount = _accountAccess.GetAccountByEmail(targetEmail);

            //Assert
            Assert.Equal(targetEmail, foundAccount.Email);
        }
    }
}
