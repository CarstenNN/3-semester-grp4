using BetBetter.DataAccess.Model;

namespace BetBetter.MVC.Controllers
{
    public interface IAccountController
    {
        /*
         * Interface for Account related controller operations
         */
        Task<Account?> GetAccountById(int id);

        Task<Account?> GetAccountByEmail(string email);
    }
}
