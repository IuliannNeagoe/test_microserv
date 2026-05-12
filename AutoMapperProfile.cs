using AutoMapper;
using PlatformService.DTOs;
using PlatformService.Models;

namespace PlatformService
{
    public class AutoMapperProfile: Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<PlatformCreateDto, Platform>();
            CreateMap<Platform, PlatformReadDto>();
        }
        
    }
}