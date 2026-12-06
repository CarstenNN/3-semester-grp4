using System;
using System.Collections.Generic;
using System.Text;
using BetBetter.DataAccess.DatabaseAccess;
using BetBetter.DataAccess.DatabaseAccess.Interfaces;
using BetBetter.DataAccess.Model;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace BetBetter.DataAccess.Test
{
    public class TestTransactionAccess
    {
        private readonly IConfiguration _inConfig;
        private readonly ITransactionAccess _transactionAccess;
        private readonly IAccountAccess _accountAccess;

        public TestTransactionAccess()
        {
            _inConfig = ConfigurationHelper.GetIConfigurationRoot();

            _transactionAccess = new TransactionAccess(_inConfig);
            _accountAccess = new AccountAccess(_inConfig);
        }

        //Tester deposit transaction, opdatering af balance og retunering af transaktionsId
        [Fact]
        public void Deposit_ValidTransaction()
        {

            // Arrange 
            int accountId = 1;
            decimal amount = 100m;

            Account? accountBefore = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountBefore);

            decimal balanceBefore = accountBefore.Balance;

            Transaction newTransaction = new(accountId, amount, Transaction.TransactionType.Deposit);


            // Act
            int transactionId = _transactionAccess.Deposit(newTransaction);


            // Assert
            Assert.True(transactionId > 0);

            Account? accountAfter = _accountAccess.GetAccountById(accountId); 
            
            Assert.NotNull(accountAfter);

            Assert.Equal(balanceBefore + amount, accountAfter.Balance);
        }

        //Tester withdraw transaction, opdatering af balance og retunering af transaktionsId
        [Fact]
        public void Withdraw_ValidTransaction()
        {

            // Arrange
            int accountId = 1;
            decimal amount = 50.00m;

            Account? accountBefore = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountBefore);

            decimal balanceBefore = accountBefore.Balance;

            Assert.True(balanceBefore >= amount);

            Transaction newTransaction = new(accountId, amount, Transaction.TransactionType.Withdraw);


            // Act

            int transactionId = _transactionAccess.Withdraw(newTransaction);


            //Assert
            Assert.True(transactionId > 0);

            Account? accountAfter = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountAfter);

            Assert.Equal(balanceBefore - amount, accountAfter.Balance);

        }

        [Fact]
        public void Withdraw_InsufficientBalance_ThrowsException()
        {
            // Arrange
            int accountId = 1;

            Account? accountBefore = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountBefore);

            decimal balanceBefore = accountBefore.Balance;

            decimal amount = balanceBefore + 100.00m;

            Transaction newTransaction = new(accountId,amount,Transaction.TransactionType.Withdraw);


            // Act & Assert
            Assert.Throws<InvalidOperationException>(() =>
                _transactionAccess.Withdraw(newTransaction));

            Account? accountAfter = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountAfter);

            Assert.Equal(balanceBefore, accountAfter.Balance);
        }

        [Fact]
        public void Withdraw_ExactBalance_UpdatesBalanceToZero()
        {
            // Arrange
            int accountId = 1;

            Account? accountBefore = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountBefore);

            decimal balanceBefore = accountBefore.Balance;

            Assert.True(balanceBefore > 0);

            Transaction newTransaction = new(accountId,balanceBefore,Transaction.TransactionType.Withdraw);


            // Act
            int transactionId = _transactionAccess.Withdraw(newTransaction);


            // Assert
            Assert.True(transactionId > 0);

            Account? accountAfter = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountAfter);

            Assert.Equal(0.00m, accountAfter.Balance);
        }

        // Tester Rollback i forbindelse med med oprettelse af bet.
        // Simuleret fejl indsat i TransactionAccess linje 64. husk at udkommentere exception efter kørsel af test
        [Fact(Skip = "Kræver simuleret exception i BetAccess")]
        public void Deposit_OperationFails_RollsBackBalance()
        {
            
            // Arrange
            int accountId = 1;
            decimal amount = 100.00m;

            Account? accountBefore = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountBefore);

            decimal balanceBefore = accountBefore.Balance;

            Transaction newTransaction = new(accountId,amount,Transaction.TransactionType.Deposit);

            // Act & Assert
            InvalidOperationException exception =
                Assert.Throws<InvalidOperationException>(() =>
                    _transactionAccess.Deposit(newTransaction));

            Assert.Equal("Simuleret fejl til rollback-test",exception.Message);

            Account? accountAfter = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountAfter);

            Assert.Equal(balanceBefore, accountAfter.Balance);
        }

    }
}
