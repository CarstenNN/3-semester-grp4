using Newtonsoft.Json;
using System.Diagnostics;
using System.Text;

namespace BetBetter.ClientDesktop.ServiceAccess
{
    public class MembershipServiceAccess : ServiceConnection, IMembershipAccess
    {
        public MembershipServiceAccess() : base("https://localhost:7241/api/bettinggroups/")
        { }

        // PUT api/bettinggroups/join
        public async Task<bool> JoinBettingGroupAsync(int accountId, int bettingGroupId)
        {
            try
            {
                UseUrl = BaseUrl + "join";
                string json = JsonConvert.SerializeObject(new { AccountId = accountId, BettingGroupId = bettingGroupId });
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await CallServicePutAsync(content);
                return response != null && response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error: " + ex);
                return false;
            }
        }

        // PUT api/bettinggroups/leave/5
        public async Task<bool> LeaveBettingGroupAsync(int accountId)
        {
            try
            {
                UseUrl = BaseUrl + "leave/" + accountId;
                var response = await CallServicePutAsync(null);
                return response != null && response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error: " + ex);
                return false;
            }
        }
    }
}