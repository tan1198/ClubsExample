using EFCoreCommon.Model;

namespace EFCoreCommon.Repositories.Interfaces
{
    public interface IClubEventRepository : IRepository<ClubEvent>
    {
        Task<IEnumerable<ClubEvent>> GetEventsByClubIdAsync(int clubId);
        Task<IEnumerable<ClubEvent>> GetUpcomingEventsAsync();
        Task<IEnumerable<ClubEvent>> GetUpcomingEventsByClubIdAsync(int clubId);
        Task<ClubEvent?> GetEventByIdAndClubIdAsync(int eventId, int clubId);
        Task<(IEnumerable<ClubEvent> Items, int TotalCount)> GetEventsByClubIdPagedAsync(int clubId, int skip, int take);
        Task<(IEnumerable<ClubEvent> Items, int TotalCount)> GetUpcomingEventsPagedAsync(int skip, int take);
    }
}