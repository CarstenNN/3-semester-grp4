using BetBetter.DataAccess.DatabaseAccess.Interfaces;
using BetBetter.DataAccess.Model;
using BetBetter.RestService.BusinessLogic.Interfaces;
using BetBetter.RestService.DTO;
using BetBetter.RestService.ModelConvert;

namespace BetBetter.RestService.BusinessLogic
{
    public class BetLogic : IBetLogic
    {
        private readonly IBetAccess _betAccess;

        public BetLogic(IBetAccess betAccess)
        {
            _betAccess = betAccess;
        }

        public async Task<int> CreateBetAsync(CreateBetDTO newBet)
        {
            if (newBet == null)
                throw new ArgumentNullException(nameof(newBet));

            if (newBet.AccountId <= 0)
                throw new ArgumentException("Ugyldigt konto ID");

            if (newBet.MatchId <= 0)
                throw new ArgumentException("Ugyldigt kamp ID");

            if (newBet.Amount <= 0)
                throw new ArgumentException("Indsatsen skal være over 0");

            if (newBet.OddsAtPlacement <= 1)
                throw new ArgumentException("Ugyldigt odds");

            if (newBet.Selection != "1" &&
                newBet.Selection != "X" &&
                newBet.Selection != "2")
                throw new ArgumentException("Ugyldigt valg");

            Bet bet = BetDTOConvert.ConvertToBet(newBet);

            return await _betAccess.CreateBetAsync(bet);
        }
    }
}