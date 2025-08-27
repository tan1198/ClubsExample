using AutoMapper;
using Clubs.DTOs;
using EFCoreCommon.Model;

namespace Clubs.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // GameClub mappings
            CreateMap<CreateGameClubDto, GameClub>()
                .ForMember(dest => dest.CreatedTime, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedTime, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Events, opt => opt.Ignore());

            CreateMap<GameClub, GameClubDto>();

            // ClubEvent mappings
            CreateMap<CreateClubEventDto, ClubEvent>()
                .ForMember(dest => dest.CreatedTime, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedTime, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Club, opt => opt.Ignore())
                .ForMember(dest => dest.ClubId, opt => opt.Ignore());

            CreateMap<ClubEvent, ClubEventDto>();

            // User mappings
            CreateMap<RegisterDto, User>()
                .ForMember(dest => dest.CreatedTime, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedTime, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
                .ForMember(dest => dest.LastLoginTime, opt => opt.Ignore());

            CreateMap<User, UserDto>();
        }
    }
}