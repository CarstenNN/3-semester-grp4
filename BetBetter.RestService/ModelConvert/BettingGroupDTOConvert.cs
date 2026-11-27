using BetBetter.DataAccess.Model;
using BetBetter.RestService.DTO;

namespace BetBetter.RestService.ModelConvert
{
    public class BettingGroupDTOConvert
    {
        public static BettingGroupDTO? GetBettingGroupDTO(BettingGroup foundBettingGroup)
        {
            return new BettingGroupDTO
            {
                Id = foundBettingGroup.Id,
                GroupName = foundBettingGroup.GroupName
            };
        }

        public static IEnumerable<BettingGroupDTO>? GetBettingGroupDTOCollection(IEnumerable<BettingGroup> foundBettingGroups)
        {
            var bettingGroupDTOs = new List<BettingGroupDTO>();
            foreach (var bettingGroup in foundBettingGroups)
            {
                bettingGroupDTOs.Add(GetBettingGroupDTO(bettingGroup));
            }
            return bettingGroupDTOs;
        }
    }
}