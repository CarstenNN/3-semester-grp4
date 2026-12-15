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
        private readonly TestDataHelper _testDataHelper; //Hjælpeklasse til forberedelse af testdata

        public TestTransactionAccess()
        {
            _inConfig = ConfigurationHelper.GetIConfigurationRoot();

            _transactionAccess = new TransactionAccess(_inConfig);
            _accountAccess = new AccountAccess(_inConfig);
            _testDataHelper = new TestDataHelper(_inConfig);
        }

        //Tester deposit transaction, opdatering af balance og retunering af transaktionsId
        [Fact]
        public async Task Deposit_ValidTransaction()
        {

            // Arrange 
            await _testDataHelper.ResetAccountBalanceAsync(1, 1000.00m);
            int accountId = 1;
            decimal amount = 100m;

            Account? accountBefore = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountBefore);

            decimal balanceBefore = accountBefore.Balance;

            Transaction newTransaction = new(accountId, amount, Transaction.TransactionType.Deposit);


            // Act
            int transactionId = await _transactionAccess.DepositAsync(newTransaction);


            // Assert
            Assert.True(transactionId > 0);

            Account? accountAfter = _accountAccess.GetAccountById(accountId); 
            
            Assert.NotNull(accountAfter);

            Assert.Equal(balanceBefore + amount, accountAfter.Balance);
        }

        //Tester withdraw transaction, opdatering af balance og retunering af transaktionsId
        [Fact]
        public async Task Withdraw_ValidTransaction()
        {

            // Arrange
            await _testDataHelper.ResetAccountBalanceAsync(1, 1000.00m);
            int accountId = 1;
            decimal amount = 50.00m;

            Account? accountBefore = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountBefore);

            decimal balanceBefore = accountBefore.Balance;

            Assert.True(balanceBefore >= amount);

            Transaction newTransaction = new(accountId, amount, Transaction.TransactionType.Withdraw);


            // Act

            int transactionId = await _transactionAccess.WithdrawAsync(newTransaction);


            //Assert
            Assert.True(transactionId > 0);

            Account? accountAfter = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountAfter);

            Assert.Equal(balanceBefore - amount, accountAfter.Balance);

        }

        [Fact]
        public async Task Withdraw_InsufficientBalance_ThrowsException()
        {
            // Arrange
            await _testDataHelper.ResetAccountBalanceAsync(1, 1000.00m);
            int accountId = 1;

            Account? accountBefore = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountBefore);

            decimal balanceBefore = accountBefore.Balance;

            decimal amount = balanceBefore + 100.00m;

            Transaction newTransaction = new(accountId,amount,Transaction.TransactionType.Withdraw);


            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _transactionAccess.WithdrawAsync(newTransaction));

            Account? accountAfter = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountAfter);

            Assert.Equal(balanceBefore, accountAfter.Balance);
        }

        [Fact]
        public async Task Withdraw_ExactBalance_UpdatesBalanceToZero()
        {
            // Arrange
            await _testDataHelper.ResetAccountBalanceAsync(1, 1000.00m);
            int accountId = 1;

            Account? accountBefore = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountBefore);

            decimal balanceBefore = accountBefore.Balance;

            Assert.True(balanceBefore > 0);

            Transaction newTransaction = new(accountId,balanceBefore,Transaction.TransactionType.Withdraw);


            // Act
            int transactionId = await _transactionAccess.WithdrawAsync(newTransaction);


            // Assert
            Assert.True(transactionId > 0);

            Account? accountAfter = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountAfter);

            Assert.Equal(0.00m, accountAfter.Balance);
        }

        // Tester Rollback i forbindelse med oprettelse af bet.
        // Formålet er at verificere, at RocllbackAsync() tilbagefører en alle udført saldoændring,
        // hvis der opstår en exception inden transaktionen registreres.
        // Simuleret fejl indsat i TransactionAccess linje 64. husk at udkommentere exception efter kørsel af test
        [Fact(Skip = "Kræver simuleret exception i BetAccess")]
        public async Task Deposit_OperationFails_RollsBackBalance()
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
                await Assert.ThrowsAsync<InvalidOperationException>(() =>
                    _transactionAccess.DepositAsync(newTransaction));

            Assert.Equal("Simuleret fejl til rollback-test", exception.Message);

            Account? accountAfter = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountAfter);

            Assert.Equal(balanceBefore, accountAfter.Balance);
        }

    }
}
