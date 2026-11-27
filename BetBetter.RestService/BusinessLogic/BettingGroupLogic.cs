using BetBetter.DataAccess.DatabaseAccess;
using BetBetter.DataAccess.Model;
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
        public int AddBettingGroup(BettingGroupDTO bettingGroup)
        {
            throw new NotImplementedException();
        }

        public bool DeleteBettingGroupById(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<BettingGroupDTO>? GetBettingGroupAll()
        {
            IEnumerable<BettingGroupDTO>? foundBettingGroups = null;

            try
            {
                foundBettingGroups = ModelConvert.BettingGroupDTOConvert.GetBettingGroupDTOCollection(_bettingGroupAccess.GetBettingGroupAll());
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
                        foundBettingGroupDTO = ModelConvert.BettingGroupDTOConvert.GetBettingGroupDTO(foundBettingGroup);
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
                        foundBettingGroupDTO = ModelConvert.BettingGroupDTOConvert.GetBettingGroupDTO(foundBettingGroup);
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
