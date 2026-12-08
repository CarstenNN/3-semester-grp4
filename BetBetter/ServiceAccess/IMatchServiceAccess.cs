using BetBetter.MVC.Model;

namespace BetBetter.MVC.ServiceAccess
{
    public interface IMatchServiceAccess
    {
        Task<IEnumerable<Match>> GetAllMatchesAsync();

        Task<Match?> GetMatchByIdAsync(int id);
    }
}
