using AutoMapper;
using BillingSystem2_0.Domain.Dto.Auth;
using BillingSystem2_0.WebApi.Models.Auth;

namespace BillingSystem2_0.WebAPI.MappingProfiles
{
    public class LoginMappingProfile : Profile
    {
        public LoginMappingProfile()
        {
            CreateMap<LoginRequest, LoginDto>();
        }
    }
}
