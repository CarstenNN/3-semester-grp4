using BetBetter.ClientDesktop.Model;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Net;

namespace BetBetter.ClientDesktop.ServiceAccess
{
    public class BettingGroupServiceAccess : ServiceConnection, IBettingGroupAccess
    {
        public BettingGroupServiceAccess() : base("https://localhost:7241/api/bettinggroups/")
        {
        }

        public async Task<IEnumerable<BettingGroup>?> GetBettingGroupsAsync()
        {
            try
            {
                UseUrl = BaseUrl;
                HttpResponseMessage? response = await CallServiceGetAsync();

                if (response?.StatusCode == HttpStatusCode.NoContent)
                {
                    return [];
                }

                if (response == null || !response.IsSuccessStatusCode)
                {
                    return null;
                }

                string content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<BettingGroup>>(content);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error: " + ex);
                return null;
            }
        }
    }
}
