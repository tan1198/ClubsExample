using EFCoreCommon.Context;
using EFCoreCommon.Model;
using EFCoreCommon.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EFCoreCommon.Repositories.Implementations
{
    public class ClubEventRepository : Repository<ClubEvent>, IClubEventRepository
    {
        public ClubEventRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ClubEvent>> GetEventsByClubIdAsync(int clubId)
        {
            return await _dbSet
                .Where(ce => ce.ClubId == clubId)
                .Include(ce => ce.Club)
                .OrderBy(ce => ce.ScheduledAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<ClubEvent>> GetUpcomingEventsAsync()
        {
            var now = DateTime.UtcNow;
            return await _dbSet
                .Where(ce => ce.ScheduledAt > now)
                .Include(ce => ce.Club)
                .OrderBy(ce => ce.ScheduledAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<ClubEvent>> GetUpcomingEventsByClubIdAsync(int clubId)
        {
            var now = DateTime.UtcNow;
            return await _dbSet
                .Where(ce => ce.ClubId == clubId && ce.ScheduledAt > now)
                .Include(ce => ce.Club)
                .OrderBy(ce => ce.ScheduledAt)
                .ToListAsync();
        }

        public async Task<ClubEvent?> GetEventByIdAndClubIdAsync(int eventId, int clubId)
        {
            return await _dbSet
                .Include(ce => ce.Club)
                .FirstOrDefaultAsync(ce => ce.Id == eventId && ce.ClubId == clubId);
        }

        public async Task<(IEnumerable<ClubEvent> Items, int TotalCount)> GetEventsByClubIdPagedAsync(int clubId, int skip, int take)
        {
            var query = _dbSet
                .Where(ce => ce.ClubId == clubId)
                .Include(ce => ce.Club);

            var totalCount = await query.CountAsync();
            
            var items = await query
                .OrderBy(ce => ce.ScheduledAt)
                .Skip(skip)
                .Take(take)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<(IEnumerable<ClubEvent> Items, int TotalCount)> GetUpcomingEventsPagedAsync(int skip, int take)
        {
            var now = DateTime.UtcNow;
            var query = _dbSet
                .Where(ce => ce.ScheduledAt > now)
                .Include(ce => ce.Club);

            var totalCount = await query.CountAsync();
            
            var items = await query
                .OrderBy(ce => ce.ScheduledAt)
                .Skip(skip)
                .Take(take)
                .ToListAsync();

            return (items, totalCount);
        }

        public override async Task<ClubEvent?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(ce => ce.Club)
                .FirstOrDefaultAsync(ce => ce.Id == id);
        }

        public override async Task<IEnumerable<ClubEvent>> GetAllAsync()
        {
            return await _dbSet
                .Include(ce => ce.Club)
                .OrderBy(ce => ce.ScheduledAt)
                .ToListAsync();
        }
    }
}