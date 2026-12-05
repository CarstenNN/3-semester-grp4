using BetBetter.RestService.BusinessLogic;
using BetBetter.RestService.DTO;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BetBetter.RestService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BettingGroupsController : ControllerBase
    {
        private readonly IBettingGroupLogic _bettingGroupLogic;
        private readonly IMembershipLogic _membershipLogic;

        //Constructor for the Account Controller with dependency injection of the IAccountLogic interface
        public BettingGroupsController(IBettingGroupLogic bettingGroupLogic, IMembershipLogic membershipLogic)
        {
            _bettingGroupLogic = bettingGroupLogic;
            _membershipLogic = membershipLogic;
        }

        // GET: api/<BettingGroupsController>
        [HttpGet]
        public ActionResult<IEnumerable<BettingGroupDTO>> GetAll()
        {
            ActionResult<IEnumerable<BettingGroupDTO>> foundReturn;

            IEnumerable<BettingGroupDTO>? foundBettingGroups = _bettingGroupLogic.GetBettingGroupAll();
            if (foundBettingGroups is not null)
            {
                if (foundBettingGroups.Any())
                {
                    foundReturn = Ok(foundBettingGroups);  // All good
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

        // GET api/<BettingGroupsController>/5
        [HttpGet("{id}")]
        public ActionResult<BettingGroupDTO> GetBettingGroupById(string id)
        {
            ActionResult<BettingGroupDTO> foundReturn = new StatusCodeResult(400); // Bad request
            bool inputValid = int.TryParse(id, out int validId);
            if (inputValid)
            {
                BettingGroupDTO? foundBettingGroup = _bettingGroupLogic.GetBettingGroupById(validId);
                if (foundBettingGroup is not null)
                {
                    foundReturn = new StatusCodeResult(204); // No content
                    if (foundBettingGroup.Id > 0)
                    {
                        foundReturn = Ok(foundBettingGroup);  // All good
                    }
                }
                else
                {
                    foundReturn = NotFound(); // Not found
                }
            }
            return foundReturn;
        }

        // POST api/<BettingGroupsController>
        [HttpPost]
        public ActionResult<int> CreateBettingGroup([FromBody] CreateBettingGroupDTO bettingGroupDTO)
        {
            ActionResult<int> foundReturn;

            try
            {
                int newId = _bettingGroupLogic.CreateBettingGroup(bettingGroupDTO);
                foundReturn = CreatedAtAction(nameof(GetBettingGroupById), new { id = newId }, newId);
            }
            catch (ArgumentException ex)
            {
                foundReturn = BadRequest(ex.Message);
            }
            return foundReturn;
        }

        // PUT api/<BettingGroupsController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        [HttpPut("/join")]
        public IActionResult JoinBettingGroup([FromBody] JoinBettingGroupDTO joinRequest)
        {
            if (joinRequest.AccountId <= 0 || joinRequest.BettingGroupId <= 0)
            {
                throw new ArgumentException("Invalid account ID or betting group ID.");
            }
            bool success = _membershipLogic.JoinBettingGroup(joinRequest.AccountId, joinRequest.BettingGroupId);

            if (success)
            {
                return Ok("Successfully joined the betting group.");
            }
            else
            {
                return BadRequest("Failed to join the betting group.");
            }
        }

        // PUT api/<BettingGroupsController>/leave/5
        [HttpPut("/leave/{id}")]
        public IActionResult LeaveBettingGroup(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid account ID.");
            }

            _membershipLogic.LeaveBettingGroup(id);
            return Ok("Successfully left the betting group.");
        }
    }
}
