using EFCoreCommon.Model;

namespace EFCoreCommon.Repositories.Interfaces
{
    public interface IClubEventRepository : IRepository<ClubEvent>
    {
        Task<IEnumerable<ClubEvent>> GetEventsByClubIdAsync(int clubId);
        Task<IEnumerable<ClubEvent>> GetUpcomingEventsAsync();
        Task<IEnumerable<ClubEvent>> GetUpcomingEventsByClubIdAsync(int clubId);
        Task<ClubEvent> GetEventByIdAndClubIdAsync(int eventId, int clubId);
    }
}