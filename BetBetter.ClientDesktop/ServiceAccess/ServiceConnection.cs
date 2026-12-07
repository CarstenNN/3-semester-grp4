using System;
using System.Collections.Generic;
using System.Text;

namespace BetBetter.ClientDesktop.ServiceAccess
{
    public abstract class ServiceConnection
    {
        private readonly HttpClient _httpEnabler;
        public string? BaseUrl { get; set; }
        public string? UseUrl { get; set; }

        public ServiceConnection(string inBaseUrl)
        {
            _httpEnabler = new HttpClient();
            BaseUrl = inBaseUrl;
            UseUrl = BaseUrl;
        }

        //Performs HTTP Get request
        public async Task<HttpResponseMessage?> CallServiceGetAsync()
        {
            HttpResponseMessage? hrm = null;
            if (UseUrl != null)
            {
                hrm = await _httpEnabler.GetAsync(UseUrl);
            }
            return hrm;
        }

        //Performs HTTP Post request
        public async Task<HttpResponseMessage?> CallServicePostAsync(StringContent postJson)
        {
            HttpResponseMessage? hrm = null;
            if (UseUrl != null)
            {
                hrm = await _httpEnabler.PostAsync(UseUrl, postJson);
            }
            return hrm;
        }

        //Performs HTTP Put request
        public async Task<HttpResponseMessage?> CallServicePutAsync(StringContent putJson)
        {
            HttpResponseMessage hrm = null;
            if (UseUrl != null)
            {
                hrm = await _httpEnabler.PutAsync(UseUrl, putJson);
            }
            return hrm;
        }

        //Performs HTTP Delete request
        public async Task<HttpResponseMessage?> CallServiceDeleteAsync()
        {
            throw new NotImplementedException();
        }
    }
}