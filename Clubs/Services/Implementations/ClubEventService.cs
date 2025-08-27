using AutoMapper;
using Clubs.DTOs;
using Clubs.Services.Interfaces;
using EFCoreCommon.Model;
using EFCoreCommon.UnitOfWork;

namespace Clubs.Services.Implementations
{
    public class ClubEventService : IClubEventService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ClubEventService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PagedResultDto<ClubEventDto>> GetEventsByClubIdPagedAsync(int clubId, PaginationDto pagination)
        {
            var (items, totalCount) = await _unitOfWork.ClubEvents.GetEventsByClubIdPagedAsync(clubId, pagination.Skip, pagination.PageSize);
            var eventDtos = _mapper.Map<IEnumerable<ClubEventDto>>(items);
            
            return new PagedResultDto<ClubEventDto>(eventDtos, pagination.PageNumber, pagination.PageSize, totalCount);
        }

        public async Task<ClubEventDto> CreateEventAsync(int clubId, CreateClubEventDto createEventDto)
        {
            // Verify club exists
            var club = await _unitOfWork.GameClubs.GetByIdAsync(clubId);
            if (club == null)
            {
                throw new InvalidOperationException("Club not found.");
            }

            // Validate scheduled time is in the future
            if (createEventDto.ScheduledAt <= DateTime.UtcNow)
            {
                throw new InvalidOperationException("Scheduled time must be in the future.");
            }

            var clubEvent = _mapper.Map<ClubEvent>(createEventDto);
            clubEvent.ClubId = clubId;

            _unitOfWork.ClubEvents.Add(clubEvent);
            await _unitOfWork.SaveChangesAsync();

            return _mapper.Map<ClubEventDto>(clubEvent);
        }
    }
}