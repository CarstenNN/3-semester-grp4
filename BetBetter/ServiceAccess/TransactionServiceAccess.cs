using BetBetter.MVC.Model;
using BetBetter.ServiceAccess;
using System.Net.Http.Json;
using System.Text.Json;

namespace BetBetter.MVC.ServiceAccess
{
    public class TransactionServiceAccess : ServiceConnection, ITransactionServiceAccess
    {
        public TransactionServiceAccess(IConfiguration inConfiguration)
            : base(inConfiguration)
        {
        }

        public async Task<int> DepositAsync(Transaction newTransaction)
        {
            using (HttpResponseMessage response =
                await CallServicePostAsync("Transactions/deposit", newTransaction))
            {
                if (!response.IsSuccessStatusCode)
                {
                    string errorMessage =
                        await response.Content.ReadAsStringAsync();

                    throw new HttpRequestException(
                        errorMessage, null, response.StatusCode);
                }

                JsonElement result =
                    await response.Content.ReadFromJsonAsync<JsonElement>();

                int transactionId = result.GetProperty("id").GetInt32();

                return transactionId;
            }
        }

        public async Task<int> WithdrawAsync(Transaction newTransaction)
        {
            using (HttpResponseMessage response =
                await CallServicePostAsync("Transactions/withdraw", newTransaction))
            {
                if (!response.IsSuccessStatusCode)
                {
                    string errorMessage =
                        await response.Content.ReadAsStringAsync();

                    throw new HttpRequestException(
                        errorMessage, null, response.StatusCode);
                }

                JsonElement result =
                    await response.Content.ReadFromJsonAsync<JsonElement>();

                int transactionId = result.GetProperty("id").GetInt32();

                return transactionId;
            }
        }
    }
}