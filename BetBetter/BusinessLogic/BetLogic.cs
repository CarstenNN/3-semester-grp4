using BetBetter.MVC.Model;
using BetBetter.MVC.ServiceAccess;

namespace BetBetter.MVC.BusinessLogic
{
    public class BetLogic : IBetLogic
    {
        private readonly IBetServiceAccess _betServiceAccess;

        public BetLogic(IBetServiceAccess betServiceAccess)
        {
            _betServiceAccess = betServiceAccess;
        }

        public async Task<int> CreateBetAsync(Bet newBet)
        {
            return await _betServiceAccess.CreateBetAsync(newBet);
        }
    }
}