using AutoMapper;
using BillingSystem2_0.Domain.Dto.Users;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.WebApi.Models.Users;

namespace BillingSystem2_0.WebAPI.MappingProfiles
{
    public class UserMappingProfile : Profile
    {
        public UserMappingProfile()
        {
            CreateMap<User, UserResponse>()
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email ?? ""));

            CreateMap<UpdateUserRequest, UpdateUserDto>()
                .ForMember(dest => dest.PasswordHash, opt => opt.MapFrom(src => src.Password ?? ""));
        }
    }
}
