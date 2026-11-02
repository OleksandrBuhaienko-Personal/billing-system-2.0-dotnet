using AutoMapper;
using BillingSystem2_0.Domain.Dto.Departments;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.WebApi.Models.Departments;

namespace BillingSystem2_0.WebAPI.MappingProfiles
{
    public class DepartmentMappingProfile : Profile 
    {
        public DepartmentMappingProfile() 
        {
            CreateMap<Department, DepartmentResponse>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name ?? ""));
            CreateMap<CreateDepartmentRequest, CreateDepartmentDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name ?? ""));
            CreateMap<UpdateDepartmentRequest, UpdateDepartmentDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name ?? ""));
        }
    }
}
