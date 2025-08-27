using Clubs.DTOs;

namespace Clubs.Services.Interfaces
{
    public interface IClubEventService
    {
        Task<PagedResultDto<ClubEventDto>> GetEventsByClubIdPagedAsync(int clubId, PaginationDto pagination);
        Task<ClubEventDto> CreateEventAsync(int clubId, CreateClubEventDto createEventDto);
    }
}