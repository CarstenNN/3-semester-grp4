using Microsoft.AspNetCore.Mvc;
using BetBetter.RestService.BusinessLogic;
using BetBetter.RestService.DTO;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BetBetter.RestService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountsController : ControllerBase
    {
        private readonly IAccountLogic _accountLogic;

        //Constructor for the Account Controller with dependency injection of the IAccountLogic interface
        public AccountsController(IAccountLogic accountLogic)
        {
            _accountLogic = accountLogic;
        }

        // GET: api/accounts
        [HttpGet]
        public ActionResult<IEnumerable<AccountDTO>> GetAccountsAll()
        {
            ActionResult<IEnumerable<AccountDTO>> foundReturn;

            IEnumerable<AccountDTO>? foundAccounts = _accountLogic.GetAllAccounts();
            if (foundAccounts is not null)
            {
                if (foundAccounts.Any())
                {
                    foundReturn = Ok(foundAccounts);  // All good
                }
                else
                {
                    foundReturn = new StatusCodeResult(204); // No content
                }
            }
            else
            {
                foundReturn = new StatusCodeResult(500); // Internal server error
            }
            return foundReturn;
        }

        // GET api/accounts/5
        [HttpGet("{id}")]
        public ActionResult<AccountDTO> GetAccountById(string id)
        {
            ActionResult<AccountDTO> foundReturn = new StatusCodeResult(400); // Bad request
            bool inputValid = int.TryParse(id, out int validId);
            if (inputValid)
            {
                AccountDTO? foundAccount = _accountLogic.GetById(validId);
                if (foundAccount is not null)
                {
                    foundReturn = new StatusCodeResult(204); // No content
                    if(foundAccount.Id > 0)
                    {
                        foundReturn = Ok(foundAccount);  // All good
                    }
                }
                else
                {
                    foundReturn = NotFound();
                }
            }
            return foundReturn;
        }

        // GET api/accounts/by-email?email=user@example.com
        [HttpGet("by-email")]
        public ActionResult<AccountDTO> GetAccountByEmail([FromQuery] string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return BadRequest();
            }

            AccountDTO? foundAccount = _accountLogic.GetByEmail(email);
            return foundAccount is null ? NotFound() : Ok(foundAccount);
        }

        // POST api/accounts
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/accounts/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/accounts/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
