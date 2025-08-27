using EFCoreCommon.Model;

namespace EFCoreCommon.Repositories.Interfaces
{
    public interface IGameClubRepository : IRepository<GameClub>
    {
        Task<GameClub?> GetByNameAsync(string name);
        Task<IEnumerable<GameClub>> SearchByNameOrDescriptionAsync(string searchTerm);
        Task<bool> ExistsByNameAsync(string name);
        Task<(IEnumerable<GameClub> Items, int TotalCount)> SearchPagedAsync(string searchTerm, int skip, int take);
    }
}