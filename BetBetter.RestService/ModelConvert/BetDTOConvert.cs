using BetBetter.DataAccess.Model;
using BetBetter.RestService.DTO;

namespace BetBetter.RestService.ModelConvert
{
    public class BetDTOConvert
    {
        public static Bet ConvertToBet(CreateBetDTO createDTO)
        {
            return new Bet
            {
                AccountId = createDTO.AccountId,
                MatchId = createDTO.MatchId,
                Amount = createDTO.Amount,
                OddsAtPlacement = createDTO.OddsAtPlacement,
                Selection = createDTO.Selection
            };
        }
    }
}