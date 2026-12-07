using BetBetter.RestService.DTO;

namespace BetBetter.RestService.BusinessLogic.Interfaces
{
    public interface IBettingGroupLogic
    {
        IEnumerable<BettingGroupDTO>? GetBettingGroupAll();
        BettingGroupDTO? GetBettingGroupById(int id);
        BettingGroupDTO? GetBettingGroupByName(string name);
        int CreateBettingGroup(CreateBettingGroupDTO bettingGroup);
        bool UpdateBettingGroup(BettingGroupDTO bettingGroup);
        bool DeleteBettingGroupById(int id);
    }
}
