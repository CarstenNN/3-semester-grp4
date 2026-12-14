using BetBetter.MVC.Model;
using BetBetter.MVC.ServiceAccess;

namespace BetBetter.MVC.BusinessLogic
{
    public class AccountLogic : IAccountLogic
    {
        private readonly IAccountServiceAccess _accountServiceAccess;

        public AccountLogic(IAccountServiceAccess accountServiceAccess)
        {
            _accountServiceAccess = accountServiceAccess;
        }

        public async Task<Account?> GetAccountByIdAsync(int id)
        {
            return await _accountServiceAccess.GetAccountByIdAsync(id);
        }
    }
}