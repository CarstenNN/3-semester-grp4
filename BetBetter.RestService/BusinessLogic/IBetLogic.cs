using BetBetter.RestService.DTO;

namespace BetBetter.RestService.BusinessLogic
{
    public interface IBetLogic
    {
        Task<int> CreateBetAsync(CreateBetDTO newBet);
    }
}