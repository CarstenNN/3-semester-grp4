using BetBetter.DataAccess.DatabaseAccess;
using BetBetter.DataAccess.Model;
using BetBetter.RestService.DTO;

namespace BetBetter.RestService.BusinessLogic
{
    public class BetLogic : IBetLogic
    {
        private readonly IBetAccess _betAccess;

        public BetLogic(IBetAccess betAccess)
        {
            _betAccess = betAccess;
        }

        public IEnumerable<Bet> GetActiveBets(int accountId)
        {
            if (accountId <= 0)
                throw new ArgumentOutOfRangeException(nameof(accountId));

            return _betAccess.GetActiveBets(accountId);
        }

        public bool PlaceBet(BetDTO bet)
        {
            if (bet.AccountId <= 0 || bet.MatchId <= 0)
                return false;

            Bet newBet = new()
            {
                AccountId = bet.AccountId,
                MatchId = bet.MatchId,
                Amount = bet.Amount,
                Selection = bet.Selection
            };

            try
            {
                _betAccess.CreateBet(newBet);
                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        }
    }
}
