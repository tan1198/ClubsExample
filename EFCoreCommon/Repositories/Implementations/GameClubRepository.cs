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

        public async Task<GameClub?> GetByNameAsync(string name)
        {
            return await _dbSet.FirstOrDefaultAsync(gc => gc.Name.ToLower() == name.ToLower());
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

        public async Task<(IEnumerable<GameClub> Items, int TotalCount)> SearchPagedAsync(string searchTerm, int skip, int take)
        {
            var query = _dbSet.Include(gc => gc.Events).AsQueryable();

            // N?u có searchTerm thì filter, n?u không thì l?y t?t c?
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var lowerSearchTerm = searchTerm.ToLower();
                query = query.Where(gc => gc.Name.ToLower().Contains(lowerSearchTerm) || 
                                         gc.Description.ToLower().Contains(lowerSearchTerm));
            }

            var totalCount = await query.CountAsync();
            
            var items = await query
                .OrderBy(gc => gc.CreatedTime)
                .Skip(skip)
                .Take(take)
                .ToListAsync();

            return (items, totalCount);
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