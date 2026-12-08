using BetBetter.MVC.Model;

namespace BetBetter.MVC.BusinessLogic
{
    public interface IAccountLogic
    {
        Task<Account?> GetAccountByIdAsync(int id);
    }
}