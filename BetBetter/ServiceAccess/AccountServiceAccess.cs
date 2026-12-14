using BetBetter.MVC.Model;
using BetBetter.ServiceAccess;
using System.Net;
using System.Net.Http.Json;

namespace BetBetter.MVC.ServiceAccess
{
    public class AccountServiceAccess : ServiceConnection, IAccountServiceAccess
    {
        public AccountServiceAccess(IConfiguration inConfiguration)
            : base(inConfiguration)
        {
        }

        public async Task<Account?> GetAccountByIdAsync(int id)
        {
            using (HttpResponseMessage response =
                await CallServiceGetAsync($"Accounts/{id}"))
            {
                if (response.StatusCode == HttpStatusCode.NotFound ||
                    response.StatusCode == HttpStatusCode.NoContent)
                {
                    return null;
                }

                response.EnsureSuccessStatusCode();

                Account? foundAccount =
                    await response.Content.ReadFromJsonAsync<Account>();

                return foundAccount;
            }
        }
    }
}