using BetBetter.MVC.Model;

namespace BetBetter.MVC.ServiceAccess
{
    public interface IAccountServiceAccess
    {
        Task<Account?> GetAccountByIdAsync(int id);

    }
}
