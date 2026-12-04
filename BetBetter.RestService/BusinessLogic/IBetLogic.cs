using BetBetter.RestService.DTO;

namespace BetBetter.RestService.BusinessLogic;

public interface IBetLogic
{
    int CreateBet(CreateBetDTO bet);
}
