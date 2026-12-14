using BetBetter.MVC.Model;

namespace BetBetter.MVC.BusinessLogic
{
    public interface IMembershipLogic
    {
        Task<bool> JoinBettingGroupAsync(JoinBettingGroup newMembership);
    }
}