using AutoMapper;
using Clubs.DTOs;
using Clubs.Services.Interfaces;
using EFCoreCommon.Model;
using EFCoreCommon.UnitOfWork;

namespace Clubs.Services.Implementations
{
    public class GameClubService : IGameClubService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GameClubService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<GameClubDto?> GetClubByIdAsync(int id)
        {
            var club = await _unitOfWork.GameClubs.GetByIdAsync(id);
            return club == null ? null : _mapper.Map<GameClubDto>(club);
        }

        public async Task<IEnumerable<GameClubDto>> GetAllClubsAsync()
        {
            var clubs = await _unitOfWork.GameClubs.GetAllAsync();
            return _mapper.Map<IEnumerable<GameClubDto>>(clubs);
        }

        public async Task<IEnumerable<GameClubDto>> SearchClubsAsync(string searchTerm)
        {
            var clubs = await _unitOfWork.GameClubs.SearchByNameOrDescriptionAsync(searchTerm ?? string.Empty);
            return _mapper.Map<IEnumerable<GameClubDto>>(clubs);
        }

        public async Task<GameClubDto> CreateClubAsync(CreateGameClubDto createClubDto)
        {
            // Check if club already exists
            var existsClub = await _unitOfWork.GameClubs.ExistsByNameAsync(createClubDto.Name);
            if (existsClub)
            {
                throw new InvalidOperationException("A club with this name already exists.");
            }

            var club = _mapper.Map<GameClub>(createClubDto);
            _unitOfWork.GameClubs.Add(club);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<GameClubDto>(club);
        }

        public async Task<bool> ClubExistsAsync(string name)
        {
            return await _unitOfWork.GameClubs.ExistsByNameAsync(name);
        }
    }
}