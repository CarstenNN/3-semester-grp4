namespace BetBetter.RestService.BusinessLogic
{
    public interface IMembershipLogic
    {
        bool JoinBettingGroup(int accountId, int bettingGroupId);
        void LeaveBettingGroup(int accountId);
    }
}
