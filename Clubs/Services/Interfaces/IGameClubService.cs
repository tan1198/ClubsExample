using Clubs.DTOs;

namespace Clubs.Services.Interfaces
{
    public interface IGameClubService
    {
        Task<GameClubDto?> GetClubByIdAsync(int id);
        Task<IEnumerable<GameClubDto>> GetAllClubsAsync();
        Task<PagedResultDto<GameClubDto>> SearchClubsPagedAsync(string? searchTerm, PaginationDto pagination);
        Task<GameClubDto> CreateClubAsync(CreateGameClubDto createClubDto);
    }
}