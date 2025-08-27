using EFCoreCommon.Model;

namespace EFCoreCommon.Repositories.Interfaces
{
    public interface IGameClubRepository : IRepository<GameClub>
    {
        Task<IEnumerable<GameClub>> SearchByNameOrDescriptionAsync(string searchTerm);
        Task<bool> ExistsByNameAsync(string name);
    }
}