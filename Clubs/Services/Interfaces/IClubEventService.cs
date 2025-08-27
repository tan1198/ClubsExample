using Clubs.DTOs;

namespace Clubs.Services.Interfaces
{
    public interface IClubEventService
    {
        Task<ClubEventDto> GetEventByIdAsync(int eventId);
        Task<ClubEventDto> GetEventByIdAndClubIdAsync(int eventId, int clubId);
        Task<IEnumerable<ClubEventDto>> GetEventsByClubIdAsync(int clubId);
        Task<IEnumerable<ClubEventDto>> GetUpcomingEventsAsync();
        Task<IEnumerable<ClubEventDto>> GetUpcomingEventsByClubIdAsync(int clubId);
        Task<ClubEventDto> CreateEventAsync(int clubId, CreateClubEventDto createEventDto);
    }
}