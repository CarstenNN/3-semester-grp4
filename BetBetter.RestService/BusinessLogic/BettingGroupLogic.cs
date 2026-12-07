using BetBetter.DataAccess.DatabaseAccess.Interfaces;
using BetBetter.DataAccess.Model;
using BetBetter.RestService.BusinessLogic.Interfaces;
using BetBetter.RestService.DTO;

namespace BetBetter.RestService.BusinessLogic
{
    public class BettingGroupLogic : IBettingGroupLogic
    {
        private readonly IBettingGroupAccess _bettingGroupAccess;

        public BettingGroupLogic(IBettingGroupAccess bettingGroupAccess)
        {
            _bettingGroupAccess = bettingGroupAccess;
        }
        public int CreateBettingGroup(CreateBettingGroupDTO bettingGroup)
        {
            if (string.IsNullOrEmpty(bettingGroup.GroupName) || bettingGroup.MaxMembers <= 0 || bettingGroup.MembersCount < 0)
            {
                throw new ArgumentException("Invalid betting group data");
            }

            return _bettingGroupAccess.CreateBettingGroup(ModelConvert.BettingGroupDTOConvert.ConvertToBettingGroup(bettingGroup));

        }

        public bool DeleteBettingGroupById(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid betting group ID");
            }
            return _bettingGroupAccess.DeleteBettingGroupById(id);
        }


        public IEnumerable<BettingGroupDTO>? GetBettingGroupAll()
        {
            IEnumerable<BettingGroupDTO>? foundBettingGroups = null;

            try
            {
                foundBettingGroups = ModelConvert.BettingGroupDTOConvert.ConvertToBettingGroupDTOCollection(_bettingGroupAccess.GetBettingGroupAll());
            }
            catch
            {
                foundBettingGroups = null;
            }
            return foundBettingGroups;
        }

        public BettingGroupDTO? GetBettingGroupById(int id)
        {
            BettingGroupDTO? foundBettingGroupDTO = null;
            try
            {
                BettingGroup? foundBettingGroup = _bettingGroupAccess.GetBettingGroupById(id);
                if (foundBettingGroup is not null)
                {
                    if (foundBettingGroup.Id > 0)
                    {
                        foundBettingGroupDTO = ModelConvert.BettingGroupDTOConvert.ConvertToBettingGroupDTO(foundBettingGroup);
                    }
                }
            }
            catch
            {
                foundBettingGroupDTO = null;
            }
            return foundBettingGroupDTO;
        }

        public BettingGroupDTO? GetBettingGroupByName(string name)
        {
            BettingGroupDTO? foundBettingGroupDTO = null;
            try
            {
                BettingGroup? foundBettingGroup = _bettingGroupAccess.GetBettingGroupByName(name);
                if (foundBettingGroup is not null)
                {
                    if (foundBettingGroup.Id > 0)
                    {
                        foundBettingGroupDTO = ModelConvert.BettingGroupDTOConvert.ConvertToBettingGroupDTO(foundBettingGroup);
                    }
                }
            }
            catch
            {
                foundBettingGroupDTO = null;
            }
            return foundBettingGroupDTO;
        }

        public bool UpdateBettingGroup(BettingGroupDTO bettingGroup)
        {
            throw new NotImplementedException();
        }
    }
}
