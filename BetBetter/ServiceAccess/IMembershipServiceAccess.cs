using BetBetter.MVC.Model;

namespace BetBetter.MVC.ServiceAccess
{
    public interface IMembershipServiceAccess
    {
        Task<bool> JoinBettingGroupAsync(JoinBettingGroup newMembership);
    }
}