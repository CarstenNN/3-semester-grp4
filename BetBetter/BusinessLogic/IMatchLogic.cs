using BetBetter.MVC.Model;

namespace BetBetter.MVC.BusinessLogic
{
    public interface IMatchLogic
    {
        Task<IEnumerable<Match>> GetAllMatchesAsync();

        Task<Match?> GetMatchByIdAsync(int id);
    }
}