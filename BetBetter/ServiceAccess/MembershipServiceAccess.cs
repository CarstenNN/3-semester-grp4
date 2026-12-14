using BetBetter.MVC.Model;
using BetBetter.ServiceAccess;
using System.Net;

namespace BetBetter.MVC.ServiceAccess
{
    public class MembershipServiceAccess : ServiceConnection, IMembershipServiceAccess
    {
        public MembershipServiceAccess(IConfiguration inConfiguration)
            : base(inConfiguration)
        {
        }

        public async Task<bool> JoinBettingGroupAsync(JoinBettingGroup newMembership)
        {
            using (HttpResponseMessage response =
                await CallServicePutAsync("BettingGroups/join", newMembership))
            {
                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    return false;
                }

                response.EnsureSuccessStatusCode();

                return true;
            }
        }
    }
}