using BetBetter.RestService.BusinessLogic.Interfaces;
using BetBetter.RestService.DTO;
using Microsoft.AspNetCore.Mvc;

namespace BetBetter.RestService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionLogic _transactionLogic;

        public TransactionsController(ITransactionLogic transactionLogic)
        {
            _transactionLogic = transactionLogic;
        }

        // POST api/Transactions/deposit
        [HttpPost("deposit")]
        public async Task<IActionResult> Deposit([FromBody] CreateTransactionDTO newTransaction)
        {
            IActionResult foundReturn;

            try
            {
                int transactionId = await _transactionLogic.DepositAsync(newTransaction);

                foundReturn = StatusCode(201, new { id = transactionId });
            }
            catch (ArgumentException exception)
            {
                foundReturn = BadRequest(exception.Message);
            }
            catch (InvalidOperationException exception)
                when (exception.Message == "Kontoen eksistere ikke")
            {
                foundReturn = NotFound(exception.Message);
            }

            return foundReturn;
        }

        // POST api/Transactions/withdraw
        [HttpPost("withdraw")]
        public async Task<IActionResult> Withdraw([FromBody] CreateTransactionDTO newTransaction)
        {
            IActionResult foundReturn;

            try
            {
                int transactionId = await _transactionLogic.WithdrawAsync(newTransaction);

                foundReturn = StatusCode(201, new { id = transactionId });
            }
            catch (ArgumentException exception)
            {
                foundReturn = BadRequest(exception.Message);
            }
            catch (InvalidOperationException exception)
                when (exception.Message == "Utilstrækkelig saldo eller kontoen eksisterer ikke")
            {
                foundReturn = Conflict(exception.Message);
            }

            return foundReturn;
        }
    }
}