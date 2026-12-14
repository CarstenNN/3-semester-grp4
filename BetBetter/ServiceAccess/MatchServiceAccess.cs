using BetBetter.MVC.Model;
using BetBetter.ServiceAccess;
using System.Net;
using System.Net.Http.Json;

namespace BetBetter.MVC.ServiceAccess
{
    public class MatchServiceAccess : ServiceConnection, IMatchServiceAccess
    {
        public MatchServiceAccess(IConfiguration inConfiguration)
            : base(inConfiguration)
        {
        }

        public async Task<IEnumerable<Match>> GetAllMatchesAsync()
        {
            using (HttpResponseMessage response =
                await CallServiceGetAsync("Matches"))
            {
                if (response.StatusCode == HttpStatusCode.NoContent)
                {
                    return new List<Match>();
                }

                response.EnsureSuccessStatusCode();

                List<Match>? foundMatches =
                    await response.Content.ReadFromJsonAsync<List<Match>>();

                return foundMatches ?? new List<Match>();
            }
        }

        public async Task<Match?> GetMatchByIdAsync(int id)
        {
            using (HttpResponseMessage response =
                await CallServiceGetAsync($"Matches/{id}"))
            {
                if (response.StatusCode == HttpStatusCode.NotFound ||
                    response.StatusCode == HttpStatusCode.NoContent)
                {
                    return null;
                }

                response.EnsureSuccessStatusCode();

                Match? foundMatch =
                    await response.Content.ReadFromJsonAsync<Match>();

                return foundMatch;
            }
        }
    }
}