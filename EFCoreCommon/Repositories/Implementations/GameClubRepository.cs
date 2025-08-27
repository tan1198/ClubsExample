using EFCoreCommon.Context;
using EFCoreCommon.Model;
using EFCoreCommon.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EFCoreCommon.Repositories.Implementations
{
    public class GameClubRepository : Repository<GameClub>, IGameClubRepository
    {
        public GameClubRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<GameClub>> SearchByNameOrDescriptionAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return await GetAllAsync();
            }

            var lowerSearchTerm = searchTerm.ToLower();
            return await _dbSet
                .Where(gc => gc.Name.ToLower().Contains(lowerSearchTerm) || 
                            gc.Description.ToLower().Contains(lowerSearchTerm))
                .ToListAsync();
        }

        public async Task<bool> ExistsByNameAsync(string name)
        {
            return await _dbSet.AnyAsync(gc => gc.Name.ToLower() == name.ToLower());
        }

        public override async Task<GameClub?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(gc => gc.Events)
                .FirstOrDefaultAsync(gc => gc.Id == id);
        }

        public override async Task<IEnumerable<GameClub>> GetAllAsync()
        {
            return await _dbSet
                .Include(gc => gc.Events)
                .ToListAsync();
        }
    }
}