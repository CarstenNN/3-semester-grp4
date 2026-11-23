using BetBetter.DataAccess.Model;

namespace BetBetter.MVC.Controllers
{
    public interface IAccountController
    {
        /*
         * Interface for Account related controller operations
         */

        Account? GetAccountById(int id);

        Account? GetAccountByEmail(string email);

    }
}
