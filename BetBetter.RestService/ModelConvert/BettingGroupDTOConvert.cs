using BetBetter.DataAccess.Model;
using BetBetter.RestService.DTO;

namespace BetBetter.RestService.ModelConvert
{
    public class BettingGroupDTOConvert
    {
        public static BettingGroupDTO? ConvertToBettingGroupDTO(BettingGroup foundBettingGroup)
        {
            return new BettingGroupDTO
            {
                Id = foundBettingGroup.Id,
                GroupName = foundBettingGroup.GroupName,
                MaxMembers = foundBettingGroup.MaxMembers
            };
        }

        public static IEnumerable<BettingGroupDTO>? ConvertToBettingGroupDTOCollection(IEnumerable<BettingGroup> foundBettingGroups)
        {
            var bettingGroupDTOs = new List<BettingGroupDTO>();
            foreach (var bettingGroup in foundBettingGroups)
            {
                bettingGroupDTOs.Add(ConvertToBettingGroupDTO(bettingGroup));
            }
            return bettingGroupDTOs;
        }

        public static BettingGroup ConvertToBettingGroup(BettingGroupDTO bettingGroupDTO)
        {
            return new BettingGroup
            {
                Id = bettingGroupDTO.Id,
                GroupName = bettingGroupDTO.GroupName,
                MaxMembers = bettingGroupDTO.MaxMembers
            };
        }

        public static BettingGroup ConvertToBettingGroup(CreateBettingGroupDTO createDTO)
        {
            return new BettingGroup
            {
                GroupName = createDTO.GroupName,
                MaxMembers = createDTO.MaxMembers
            };
        }
    }
}