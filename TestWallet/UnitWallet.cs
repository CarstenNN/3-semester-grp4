using BetBetter.DataAccess.Model;
using Xunit;

namespace TestWallet
{
    public class UnitWallet
    {
        [Fact]
        public void Deposit()
        {
            // Arrange
            var wallet = new Wallet();
            // Act
            wallet.Deposit(100);
            // Assertz
            Assert.Equal(100, wallet.Balance);
        }

        [Fact]
        public void Withdraw()
        {
            // Arrange
            var wallet = new Wallet();
            wallet.Deposit(100);
            // Act
            wallet.Withdraw(40);
            // Assert
            Assert.Equal(60, wallet.Balance);
        }
    }
}
