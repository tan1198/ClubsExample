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

        public async Task<ClubEventDto?> GetEventByIdAsync(int eventId)
        {
            var clubEvent = await _unitOfWork.ClubEvents.GetByIdAsync(eventId);
            return clubEvent == null ? null : _mapper.Map<ClubEventDto>(clubEvent);
        }

        public async Task<ClubEventDto?> GetEventByIdAndClubIdAsync(int eventId, int clubId)
        {
            var clubEvent = await _unitOfWork.ClubEvents.GetEventByIdAndClubIdAsync(eventId, clubId);
            return clubEvent == null ? null : _mapper.Map<ClubEventDto>(clubEvent);
        }

        public async Task<IEnumerable<ClubEventDto>> GetEventsByClubIdAsync(int clubId)
        {
            var events = await _unitOfWork.ClubEvents.GetEventsByClubIdAsync(clubId);
            return _mapper.Map<IEnumerable<ClubEventDto>>(events);
        }

        public async Task<IEnumerable<ClubEventDto>> GetUpcomingEventsAsync()
        {
            var events = await _unitOfWork.ClubEvents.GetUpcomingEventsAsync();
            return _mapper.Map<IEnumerable<ClubEventDto>>(events);
        }

        public async Task<IEnumerable<ClubEventDto>> GetUpcomingEventsByClubIdAsync(int clubId)
        {
            var events = await _unitOfWork.ClubEvents.GetUpcomingEventsByClubIdAsync(clubId);
            return _mapper.Map<IEnumerable<ClubEventDto>>(events);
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