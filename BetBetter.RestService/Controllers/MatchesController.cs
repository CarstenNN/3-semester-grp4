using BetBetter.RestService.BusinessLogic;
using BetBetter.RestService.DTO;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BetBetter.RestService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MatchesController : ControllerBase
    {
        private readonly IMatchLogic _matchLogic;

        //Constructor for the Match Controller with dependency injection of the IMatchLogic interface
        public MatchesController(IMatchLogic matchLogic)
        {
            _matchLogic = matchLogic;
        }

        // GET: api/matches
        [HttpGet]
        public ActionResult<IEnumerable<MatchDTO>> GetMatchesAll()
        {
            ActionResult<IEnumerable<MatchDTO>> foundReturn;

            IEnumerable<MatchDTO>? foundMatches = _matchLogic.GetAllMatches();
            if (foundMatches is not null)
            {
                if (foundMatches.Any())
                {
                    foundReturn = Ok(foundMatches);  // All good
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

        // GET api/matches/5
        [HttpGet("{id}")]
        public ActionResult<MatchDTO> GetMatchById(string id)
        {
            ActionResult<MatchDTO> foundReturn = new StatusCodeResult(400); // Bad request
            bool inputValid = int.TryParse(id, out int validId);
            if (inputValid)
            {
                MatchDTO? foundMatch = _matchLogic.GetMatchById(validId);
                if (foundMatch is not null)
                {
                    foundReturn = new StatusCodeResult(204); // No content
                    if (foundMatch.Id > 0)
                    {
                        foundReturn = Ok(foundMatch);  // All good
                    }
                }
                else
                {
                    foundReturn = NotFound();
                }
            }
            return foundReturn;
        }

        // POST api/<MatchesController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<MatchesController>/5
        [HttpPut("{id}")]
        public ActionResult Put(int id, [FromBody] MatchDTO match)
        {
            // Formattet for datetime er: "2026-12-14T18:30:00"
            if (id != match.Id)
            {
                return BadRequest("ID in URL does not match ID in body");
            }

            try
            {
                bool updateSuccessful = _matchLogic.UpdateMatch(match);
                if (updateSuccessful)
                {
                    return Ok("Match updated successfully");
                }
                else
                {
                    return StatusCode(500, "Failed to update match");
                }

            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE api/<MatchesController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
