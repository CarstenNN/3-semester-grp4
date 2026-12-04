using BetBetter.DataAccess.Model;
using System.Net;
using System.Net.Http.Json;

namespace BetBetter.MVC.Controllers;

public class AccountController : IAccountController
{
    private readonly HttpClient _httpClient;

    // HTTP client er sat in i controlleren gennem constructoren, giver mulighed for dependency injection og nemmere test.
    public AccountController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("RestService");
    }

    public Task<Account?> GetAccountById(int id)
    {
        return GetAccountAsync($"api/accounts/{id}");
    }

    public Task<Account?> GetAccountByEmail(string email)
    {
        return GetAccountAsync($"api/accounts/by-email?email={Uri.EscapeDataString(email)}");
    }

    private async Task<Account?> GetAccountAsync(string requestUri)
    {
        using HttpResponseMessage response = await _httpClient.GetAsync(requestUri);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Account>();
    }
}
