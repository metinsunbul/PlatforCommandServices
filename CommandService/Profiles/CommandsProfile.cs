using AutoMapper;
using CommandService.Dtos;
using CommandsService.Models;
using PlatformService;

namespace Commandservice.Profiles
{
    public class CommandsProfile : Profile
    {
        public CommandsProfile()
        {
            //Source -> Target
            CreateMap<Platform, PlatformReadDto>();
            CreateMap<CommandCreateDto, Command>();
            CreateMap<Command, CommandReadDto>();
            /*  3. AutoMapper Mapping (CommandsProfile.cs)
                Ensure you map PlatformPublishedDto to your Platform model (Id -> ExternalID):*/
            CreateMap<PlatformPublishedDto, Platform>()
                .ForMember(dest => dest.ExternalId, opt => opt.MapFrom(src => src.Id));
            CreateMap<GrpcPlatformModel, Platform>()
                .ForMember(dest => dest.ExternalId, opt => opt.MapFrom(src => src.PlatformId))
                .ForMember(dest => dest.Commands, opt => opt.Ignore());
        }
    }
}