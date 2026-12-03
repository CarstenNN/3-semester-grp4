using BetBetter.ClientDesktop.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Text;

namespace BetBetter.ClientDesktop.ServiceAccess
{

    public class MatchServiceAccess : ServiceConnection, IMatchAccess
    {
        public MatchServiceAccess() : base("https://localhost:7241/api/matches/")
        { }
        public async Task<IEnumerable<Match>?>? GetMatchesAsync(int id = -1)
        {
            IEnumerable<Match>? matchesFromService = null;

            UseUrl = BaseUrl;
            bool oneMatchById = (id > 0);
            if (oneMatchById)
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

                        if (oneMatchById)
                        {
                            Match? foundMatch = JsonConvert.DeserializeObject<Match>(responseContent);
                            if (foundMatch != null)
                            {
                                matchesFromService = [foundMatch];
                            }
                        }
                        else
                        {
                            matchesFromService = JsonConvert.DeserializeObject<List<Match>>(responseContent);
                        }
                    }
                    else if (ServiceResponse.StatusCode == HttpStatusCode.NoContent)
                    {
                        matchesFromService = new List<Match>();
                    }
                }

                else
                {
                    Debug.WriteLine("Error: HTTP statuscode is out of the 200-range");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error: " + ex.ToString());
                matchesFromService = null;
            }
            return matchesFromService;
        }

        public async Task<int> SaveMatchAsync(Match matchToSave)
        {
            throw new NotImplementedException();
        }
    }
}

