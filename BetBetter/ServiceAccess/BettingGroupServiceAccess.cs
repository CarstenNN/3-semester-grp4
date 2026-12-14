using BetBetter.MVC.Model;
using BetBetter.ServiceAccess;
using System.Net;
using System.Net.Http.Json;

namespace BetBetter.MVC.ServiceAccess
{
    public class BettingGroupServiceAccess : ServiceConnection, IBettingGroupServiceAccess
    {
        public BettingGroupServiceAccess(IConfiguration inConfiguration)
            : base(inConfiguration)
        {
        }

        public async Task<IEnumerable<BettingGroup>> GetAllBettingGroupsAsync()
        {
            using (HttpResponseMessage response =
                await CallServiceGetAsync("BettingGroups"))
            {
                if (response.StatusCode == HttpStatusCode.NoContent)
                {
                    return new List<BettingGroup>();
                }

                response.EnsureSuccessStatusCode();

                List<BettingGroup>? foundBettingGroups =
                    await response.Content.ReadFromJsonAsync<List<BettingGroup>>();

                return foundBettingGroups ?? new List<BettingGroup>();
            }
        }
    }
}