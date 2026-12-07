using BetBetter.RestService.DTO;

namespace BetBetter.RestService.BusinessLogic.Interfaces
{
    public interface IBetLogic
    {
        Task<int> CreateBetAsync(CreateBetDTO newBet);
    }
}