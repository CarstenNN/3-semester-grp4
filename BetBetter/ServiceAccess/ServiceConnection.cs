using System.Net.Http.Json;

namespace BetBetter.ServiceAccess
{
    public abstract class ServiceConnection
    {
        // Ved at gøre HttpClient statisk oprettes en fælles instans for alle ServiceAccess instanser.
        private static readonly HttpClient _httpEnabler = new HttpClient();

        public string BaseUrl { get; }

        public ServiceConnection(IConfiguration inConfiguration)
        {
            BaseUrl = inConfiguration["ServiceUrlToUse"]
                ?? throw new InvalidOperationException("ServiceUrlToUse mangler");
        }

        public async Task<HttpResponseMessage> CallServiceGetAsync(string url)
        {
            return await _httpEnabler.GetAsync(BaseUrl + url);
        }

        // Ved at bruge System.Net.Http.Json til automatisk at konverterer til JSON kan vi i stedet sende objektet.
        // Vi bruger den Generisk type T, compileren udleder selv typen udfra de parameter vi sender med
        // Metoden kan genbruges til alle typer.
        public async Task<HttpResponseMessage> CallServicePostAsync<T>(string url, T data)
        {
            return await _httpEnabler.PostAsJsonAsync(BaseUrl + url, data);
        }

        public async Task<HttpResponseMessage> CallServicePutAsync<T>(string url, T data)
        {
            return await _httpEnabler.PutAsJsonAsync(BaseUrl + url, data);
        }
    }
}