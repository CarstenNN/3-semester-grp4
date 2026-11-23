using BetBetter.DataAccess.DatabaseAccess;
using BetBetter.DataAccess.Model;
using Microsoft.Extensions.Configuration;


namespace BetBetter.MVC.Controllers;

        /*
         * Controller for Account related operations
         */
    public class AccountController : IAccountController
    {

        private readonly AccountAccess _accountAccess;

         /*
         * Constructor for the Account Controller
         */
        public AccountController(IConfiguration configuration) 
        {
            _accountAccess = new AccountAccess(configuration);

        }

        public Account? GetAccountById(int id)
        {
            return _accountAccess.GetAccountById(id);
        }

        public Account? GetAccountByEmail(string email)
        {
            return _accountAccess.GetAccountByEmail(email);
        }
    }
