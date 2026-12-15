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
        private readonly AccountAccess _accountAccess;
        private readonly TestDataHelper _testDataHelper; //Hjælpeklasse til forberedelse af testdata

        public TestBetAccess()
        {
            _inConfig = ConfigurationHelper.GetIConfigurationRoot();
            _betAccess = new BetAccess(_inConfig);
            _accountAccess = new AccountAccess(_inConfig);
            _testDataHelper = new TestDataHelper(_inConfig);
        }

        // Tester om der returneres gyldigt betId efter skrivning til Databasen
        [Fact]
        public async Task CreateBet_ValidBet_ReturnsId()
        {
            // Arrange
            await _testDataHelper.ResetAccountBalanceAsync(1, 1000.00m);
            await _testDataHelper.ResetMatchAsync(1, DateTime.Now.AddDays(1), 3.20m);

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

        // Tester om der kastes Exception når oddset er ændret inden bet skrives til Databasen
        [Fact]
        public async Task CreateBet_ChangedOdds_ThrowsException()
        {
            // Arrange
            await _testDataHelper.ResetAccountBalanceAsync(1, 1000.00m);
            await _testDataHelper.ResetMatchAsync(1, DateTime.Now.AddDays(1), 3.20m);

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

            Assert.Equal("Oddset er ændret. Accepter det nye odds og prøv igen", exception.Message);
        }

        // Tester om gyldigt bet trækker det korrekt beløb brugerens saldo
        [Fact]
        public async Task CreateBet_ValidBet_DecreasesBalance()
        {
            // Arrange
            await _testDataHelper.ResetAccountBalanceAsync(1, 1000.00m);
            await _testDataHelper.ResetMatchAsync(1, DateTime.Now.AddDays(1), 3.20m);

            int accountId = 1;
            int matchId = 1;
            decimal amount = 10.00m;
            decimal oddsAtPlacement = 3.20m;
            string selection = "1";

            Account? accountBefore = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountBefore);
            Assert.True(accountBefore.Balance >= amount);

            decimal balanceBefore = accountBefore.Balance;

            Bet newBet = new(accountId, matchId, amount, oddsAtPlacement, selection);

            // Act
            int betId = await _betAccess.CreateBetAsync(newBet);

            // Assert
            Account? accountAfter = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountAfter);
            Assert.True(betId > 0);
            Assert.Equal(balanceBefore - amount, accountAfter.Balance);
        }

        // Tester om brugerens saldo forbliver uændret, når et bet afvises
        [Fact]
        public async Task CreateBet_ChangedOdds_BalanceUnchanged()
        {
            // Arrange
            await _testDataHelper.ResetAccountBalanceAsync(1, 1000.00m);
            await _testDataHelper.ResetMatchAsync(1, DateTime.Now.AddDays(1), 3.20m);

            int accountId = 1;
            int matchId = 1;
            decimal amount = 10.00m;
            decimal oddsAtPlacement = 2.50m;
            string selection = "1";

            Account? accountBefore = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountBefore);
            Assert.True(accountBefore.Balance >= amount);

            decimal balanceBefore = accountBefore.Balance;

            Bet newBet = new(accountId, matchId, amount, oddsAtPlacement, selection);

            // Act
            InvalidOperationException exception =
                await Assert.ThrowsAsync<InvalidOperationException>(() =>
                    _betAccess.CreateBetAsync(newBet));

            // Assert
            Account? accountAfter = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountAfter);
            Assert.Equal("Oddset er ændret. Accepter det nye odds og prøv igen", exception.Message);
            Assert.Equal(balanceBefore, accountAfter.Balance);
        }

        // Tester at brugeren ikke kan oprette et bet med en indsats der overstiger brugeren saldo
        [Fact]
        public async Task CreateBet_InsufficientBalance_ThrowsException()
        {
            // Arrange
            await _testDataHelper.ResetAccountBalanceAsync(1, 1000.00m);
            await _testDataHelper.ResetMatchAsync(1, DateTime.Now.AddDays(1), 3.20m);

            int accountId = 1;
            int matchId = 1;
            decimal oddsAtPlacement = 3.20m;
            string selection = "1";

            Account? accountBefore = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountBefore);

            decimal balanceBefore = accountBefore.Balance;
            decimal amount = balanceBefore + 10.00m;

            Bet newBet = new(accountId, matchId, amount, oddsAtPlacement, selection);

            // Act
            InvalidOperationException exception =
                await Assert.ThrowsAsync<InvalidOperationException>(() =>
                    _betAccess.CreateBetAsync(newBet));

            // Assert
            Account? accountAfter = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountAfter);
            Assert.Equal("Konto findes ikke eller saldo er for lav", exception.Message);
            Assert.Equal(balanceBefore, accountAfter.Balance);
        }

        // Tester at et bet ikke kan placeres på en kamp der er startet
        [Fact]
        public async Task CreateBet_MatchStarted_ThrowsException()
        {
            // Arrange
            await _testDataHelper.ResetAccountBalanceAsync(1, 1000.00m);
            await _testDataHelper.ResetMatchAsync(2, DateTime.Now.AddDays(-1), 3.20m);

            int accountId = 1;
            int matchId = 2;
            decimal amount = 10.00m;
            decimal oddsAtPlacement = 3.20m;
            string selection = "1";

            Account? accountBefore = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountBefore);
            Assert.True(accountBefore.Balance >= amount);

            decimal balanceBefore = accountBefore.Balance;

            Bet newBet = new(accountId, matchId, amount, oddsAtPlacement, selection);

            // Act
            InvalidOperationException exception =
                await Assert.ThrowsAsync<InvalidOperationException>(() =>
                    _betAccess.CreateBetAsync(newBet));

            // Assert
            Account? accountAfter = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountAfter);
            Assert.Equal("Kampen er allerede startet", exception.Message);
            Assert.Equal(balanceBefore, accountAfter.Balance);
        }

        // Tester fejlhåndtering når der forsøges at placeres et bet på en ikke eksisterende kamp
        [Fact]
        public async Task CreateBet_MatchNotFound_ThrowsException()
        {
            // Arrange
            await _testDataHelper.ResetAccountBalanceAsync(1, 1000.00m);

            int accountId = 1;
            int matchId = 999999;
            decimal amount = 10.00m;
            decimal oddsAtPlacement = 3.20m;
            string selection = "1";

            Account? accountBefore = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountBefore);
            Assert.True(accountBefore.Balance >= amount);

            decimal balanceBefore = accountBefore.Balance;

            Bet newBet = new(accountId, matchId, amount, oddsAtPlacement, selection);

            // Act
            InvalidOperationException exception =
                await Assert.ThrowsAsync<InvalidOperationException>(() =>
                    _betAccess.CreateBetAsync(newBet));

            // Assert
            Account? accountAfter = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountAfter);
            Assert.Equal("Kampen findes ikke", exception.Message);
            Assert.Equal(balanceBefore, accountAfter.Balance);
        }

        // Tester at der bliver foretaget RollBack når brugerens saldo er blevet ændret, men INSERT bet fejler.
        // Simuleret fejl findes i BetAccess linje 105
        [Fact(Skip = "Kræver simuleret exception i BetAccess")]
        public async Task CreateBet_InsertFails_RollsBackBalance()
        {
            // Arrange
            int accountId = 1;
            int matchId = 1;
            decimal amount = 10.00m;
            decimal oddsAtPlacement = 3.20m;
            string selection = "1";

            Account? accountBefore = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountBefore);
            Assert.True(accountBefore.Balance >= amount);

            decimal balanceBefore = accountBefore.Balance;

            Bet newBet = new(accountId, matchId, amount, oddsAtPlacement, selection);

            // Act
            InvalidOperationException exception =
                await Assert.ThrowsAsync<InvalidOperationException>(() =>
                    _betAccess.CreateBetAsync(newBet));

            // Assert
            Account? accountAfter = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountAfter);
            Assert.Equal("Simuleret fejl ved oprettelse af bet", exception.Message);
            Assert.Equal(balanceBefore, accountAfter.Balance);
        }

        // Tester at to samtidige bet ikke kan resultere i resultere i negativ saldo.
        // ved at bruge Task.WhenAll() kan vi afvente flere asynkrone operationer samlet.
        [Fact]
        public async Task CreateBet_ConcurrentBets_PreventsNegativeBalance()
        {
            // Arrange
            await _testDataHelper.ResetAccountBalanceAsync(4, 100.00m);
            await _testDataHelper.ResetMatchAsync(1, DateTime.Now.AddDays(1), 3.20m);

            int accountId = 4;
            int matchId = 1;
            decimal amount = 75.00m;
            decimal oddsAtPlacement = 3.20m;
            string selection = "1";

            Account? accountBefore = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountBefore);
            Assert.Equal(100.00m, accountBefore.Balance);

            Bet firstBet = new(accountId, matchId, amount, oddsAtPlacement, selection);
            Bet secondBet = new(accountId, matchId, amount, oddsAtPlacement, selection);

            // Act
            Task<int> firstTask = _betAccess.CreateBetAsync(firstBet);
            Task<int> secondTask = _betAccess.CreateBetAsync(secondBet);

            try
            {
                await Task.WhenAll(firstTask, secondTask);
            }
            catch (InvalidOperationException)
            {
                // Her forventer vi at en af transaktionerne fejler.
            }

            // Assert
            int successfulBets = 0;
            int failedBets = 0;

            foreach (Task<int> task in new[] { firstTask, secondTask })
            {
                if (task.IsCompletedSuccessfully)
                {
                    int betId = await task;
                    Assert.True(betId > 0);
                    successfulBets++;
                }
                else if (task.IsFaulted)
                {
                    InvalidOperationException exception =
                        Assert.IsType<InvalidOperationException>(
                            task.Exception!.InnerException);

                    Assert.Equal("Konto findes ikke eller saldo er for lav",
                        exception.Message);

                    failedBets++;
                }
            }

            Account? accountAfter = _accountAccess.GetAccountById(accountId);

            Assert.NotNull(accountAfter);
            Assert.Equal(1, successfulBets);
            Assert.Equal(1, failedBets);
            Assert.Equal(25.00m, accountAfter.Balance);
            Assert.True(accountAfter.Balance >= 0);
        }
    }
}