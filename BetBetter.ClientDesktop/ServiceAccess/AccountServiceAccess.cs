using BetBetter.ClientDesktop.Model;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Json.Serialization;
using Newtonsoft.Json;
using System.Diagnostics;

namespace BetBetter.ClientDesktop.ServiceAccess
{
    public class AccountServiceAccess : ServiceConnection, IAccountAccess
    {
        public AccountServiceAccess() : base("https://localhost:7241/api/accounts/")
        { }
        public async Task<IEnumerable<Account>?>? GetAccountsAsync(int id = -1)
        {
            IEnumerable<Account>? accountsFromService = null;

            UseUrl = BaseUrl;
            bool oneAccountById = (id > 0);
            if (oneAccountById)
            {
                UseUrl += id;
            }
            try
            {
                var ServiceResponse = await CallServiceGetAsync();
                if (ServiceResponse != null && ServiceResponse.IsSuccessStatusCode)
                {
                    if (ServiceResponse.StatusCode == HttpStatusCode.OK)
                    {
                        string responseContent = await ServiceResponse.Content.ReadAsStringAsync();

                        if (oneAccountById)
                        {
                            Account? foundAccount = JsonConvert.DeserializeObject<Account>(responseContent);
                            if (foundAccount != null)
                            {
                                accountsFromService = [foundAccount];
                            }
                        }
                        else
                        {
                            accountsFromService = JsonConvert.DeserializeObject<List<Account>>(responseContent);
                        }
                    }
                    else if (ServiceResponse.StatusCode == HttpStatusCode.NoContent)
                    {
                        accountsFromService = new List<Account>();
                    }
                }

                else
                {
                    Debug.WriteLine("Errer: HTTP statuscode is out of the 200-range");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error: " + ex.ToString());
                accountsFromService = null;
            }
            return accountsFromService;
        }

        public async Task<int> SaveAccountAsync(Account accountToSave)
        {
            throw new NotImplementedException();
        }
    }
}