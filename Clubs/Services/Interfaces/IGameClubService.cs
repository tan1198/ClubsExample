using Clubs.DTOs;

namespace Clubs.Services.Interfaces
{
    public interface IGameClubService
    {
        Task<GameClubDto> GetClubByIdAsync(int id);
        Task<IEnumerable<GameClubDto>> GetAllClubsAsync();
        Task<IEnumerable<GameClubDto>> SearchClubsAsync(string? searchTerm);
        Task<GameClubDto> CreateClubAsync(CreateGameClubDto createClubDto);
        Task<bool> ClubExistsAsync(string name);
    }
}