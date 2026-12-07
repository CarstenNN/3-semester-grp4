namespace BetBetter.RestService.BusinessLogic.Interfaces
{
    public interface IMembershipLogic
    {
        
        Task<bool> JoinBettingGroupAsync(int accountId, int bettingGroupId);
        void LeaveBettingGroup(int accountId);
    }
}
