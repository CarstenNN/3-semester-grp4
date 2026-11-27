using BetBetter.RestService.DTO;

namespace BetBetter.RestService.BusinessLogic
{
    public interface IBetLogic
    {
        bool PlaceBet(BetDTO bet);
    }
}