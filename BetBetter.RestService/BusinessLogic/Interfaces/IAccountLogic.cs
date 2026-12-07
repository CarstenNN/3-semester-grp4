using BetBetter.RestService.DTO;
namespace BetBetter.RestService.BusinessLogic.Interfaces
{
    public interface IAccountLogic
    {
        IEnumerable<AccountDTO>? GetAllAccounts();
        AccountDTO? GetById(int id);
        AccountDTO? GetAccountByEmail(string email);
        
    }
}
