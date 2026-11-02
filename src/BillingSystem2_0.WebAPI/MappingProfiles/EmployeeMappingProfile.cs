using AutoMapper;
using BillingSystem2_0.Domain.Dto.Employees;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.WebApi.Models.Employees;

namespace BillingSystem2_0.WebAPI.MappingProfiles
{
    public class EmployeeMappingProfile : Profile
    {
        public EmployeeMappingProfile()
        {
            //Employee fields mapping configuration
            CreateMap<Employee, EmployeeResponse>()
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName ?? ""))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName ?? ""))
                .ForMember(dest => dest.Department, opt => opt.MapFrom(src => !src.Department.IsDeleted ? src.Department : null))
                .ForMember(dest => dest.Project, opt => opt.MapFrom(src => !src.Project.IsDeleted ? src.Project : null));

            CreateMap<UpdateEmployeeRequest, UpdateEmployeeDto>()
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName ?? ""))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName ?? ""));

            CreateMap<CreateEmployeeRequest, CreateEmployeeDto>()
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName ?? ""))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName ?? ""));
        }
    }
}
