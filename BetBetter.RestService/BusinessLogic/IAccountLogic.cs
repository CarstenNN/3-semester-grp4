using BetBetter.RestService.DTO;
namespace BetBetter.RestService.BusinessLogic
{
    public interface IAccountLogic
    {
        IEnumerable<AccountDTO>? GetAllAccounts();
        AccountDTO? GetById(int id);
        AccountDTO? GetByEmail(string email);
        AccountDTO? GetByFirstName(string firstName);
        int AddAccount(AccountDTO account);
        bool UpdateAccount(AccountDTO account);
        bool DeleteAccountById(int id);
    }
}
