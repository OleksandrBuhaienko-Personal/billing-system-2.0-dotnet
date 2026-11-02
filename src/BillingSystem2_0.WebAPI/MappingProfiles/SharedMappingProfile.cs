using AutoMapper;
using BillingSystem2_0.Domain.Dto.Shared;
using BillingSystem2_0.WebApi.Models.Shared;

namespace BillingSystem2_0.WebAPI.MappingProfiles
{
    public class SharedMappingProfile : Profile
    {
        public SharedMappingProfile()
        {
            CreateMap<ItemsCountDto, ItemsCountResponse>();
        }
    }
}
