using BetBetter.DataAccess.Model;

namespace TestTransaction
{
    public class TestTransaction
    {
        [Fact]
        public void DepositBalance()
        {
            // Arrange
            var account = new Account()

            {
                Id = 1,
                Balance = 100
            };

            // Act
            account.Deposit(60);

            // Assert
            Assert.Equal(160, account.Balance);
            Assert.Single(account.Transactions);

        }
    }
}
