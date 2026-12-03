using BetBetter.DataAccess.DatabaseAccess;
using BetBetter.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.DataAccess.Test
{
    public class TestConcurrency
    {

        private readonly MembershipAccess _membershipAccess;
        private readonly AccountAccess _accountAccess;

        [Fact]
        public async Task ConcurrencyGroupLimit()
        {

        // Gruppen har maxMembers = 8 og præcis 7 medlemmer.
        // Begge konti findes og er ikke medlem af en gruppe.

        int bettingGroupId = 1;
            int[] accountIds = [20, 21];

            bool[] results = await Task.WhenAll(
                accountIds.Select(accountId =>
                    Task.Run(() => _membershipAccess.JoinBettingGroup(accountId, bettingGroupId))));

            Assert.Equal(1, results.Count(joined => joined));

            IEnumerable<Account>? accounts = _accountAccess.GetAccountAll();
            Assert.NotNull(accounts);
            Assert.Equal(
                8,
                accounts.Count(account => account.BettingGroupId == bettingGroupId));
        }
    }
}
