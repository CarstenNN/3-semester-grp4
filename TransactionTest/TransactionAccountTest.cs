using BetBetter.DataAccess.Model;
using Xunit;

namespace TransactionTest
{
    public class TransactionAccountTest
    {

        [Fact]
        public void DepositBalance()
        {
            // Arrange
            var account = new Account


            {
                AccountId = 1,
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
