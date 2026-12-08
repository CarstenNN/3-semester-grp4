using BetBetter.MVC.Model;
using BetBetter.ServiceAccess;
using System.Net.Http.Json;
using System.Text.Json;

namespace BetBetter.MVC.ServiceAccess
{
    public class BetServiceAccess : ServiceConnection, IBetServiceAccess
    {
        public BetServiceAccess(IConfiguration inConfiguration)
            : base(inConfiguration)
        {
        }

        public async Task<int> CreateBetAsync(Bet newBet)
        {
            using (HttpResponseMessage response =
                await CallServicePostAsync("Bets", newBet))
            {
                if (!response.IsSuccessStatusCode)
                {
                    string errorMessage =
                        await response.Content.ReadAsStringAsync();

                    throw new HttpRequestException(
                        errorMessage, null, response.StatusCode);
                }

                // ReadFromJsonAsync er en extension metode fra System.Net.Http.Json.
                // Metoden læser og deserialiserer automatisk responsens JSON-indhold
                // til et JsonElement fra System.Text.Json.
                JsonElement result =
                    await response.Content.ReadFromJsonAsync<JsonElement>();

                int betId = result.GetProperty("id").GetInt32();

                return betId;
            }
        }
    }
}