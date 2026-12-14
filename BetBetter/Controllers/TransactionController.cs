using BetBetter.MVC.BusinessLogic;
using BetBetter.MVC.Model;
using Microsoft.AspNetCore.Mvc;

namespace BetBetter.MVC.Controllers
{
    public class TransactionController : Controller
    {
        private readonly ITransactionLogic _transactionLogic;

        public TransactionController(ITransactionLogic transactionLogic)
        {
            _transactionLogic = transactionLogic;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deposit(Transaction newTransaction)
        {
            // Henter den valgte brugers AccountId fra Session State.
            // Hvis der ikke er valgt en bruger, omdirigeres brugeren
            // til forsiden for at vælge en konto.
            int? accountId = HttpContext.Session.GetInt32("AccountId");

            if (accountId == null)
            {
                return RedirectToAction("Index", "Home");
            }

            newTransaction.AccountId = accountId.Value;

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int transactionId =
                await _transactionLogic.DepositAsync(newTransaction);

            TempData["SuccessMessage"] =
                $"Indbetaling gennemført. Transaktions-ID: {transactionId}";

            return RedirectToAction("Index", "Account"); // Når en transaktion er gennemført, bliver brugeren omdirigeret til sin kontoside.
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Withdraw(Transaction newTransaction)
        {
            int? accountId = HttpContext.Session.GetInt32("AccountId");

            if (accountId == null)
            {
                return RedirectToAction("Index", "Home");
            }

            newTransaction.AccountId = accountId.Value;

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int transactionId =
                await _transactionLogic.WithdrawAsync(newTransaction);

            TempData["SuccessMessage"] =
                $"Udbetaling gennemført. Transaktions-ID: {transactionId}";

            return RedirectToAction("Index", "Account"); // Når en transaktion er gennemført, bliver brugeren omdirigeret til sin kontoside.
        }
    }
}