using AutoMapper;
using BillingSystem2_0.Domain.Dto.Workdays;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.WebApi.Models.Workdays;

namespace BillingSystem2_0.WebAPI.MappingProfiles
{
    public class WorkdayMappingProfile : Profile
    {
        public WorkdayMappingProfile()
        {
            CreateMap<Workday, WorkdayResponse>()
                .ForMember(dest => dest.Hours, opt => opt.MapFrom(src => src.Hours))
                .ForMember(dest => dest.EmployeeId, opt => opt.MapFrom(src => src.EmployeeId))
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.Date));

            CreateMap<CreateWorkdayRequest, CreateWorkdayDto>()
                .ForMember(dest => dest.Hours, opt => opt.MapFrom(src => src.Hours))
                .ForMember(dest => dest.EmployeeId, opt => opt.MapFrom(src => src.EmployeeId))
                .ForMember(dest => dest.Date, opt => opt.MapFrom(src => src.Date));

            CreateMap<UpdateWorkdayRequest, UpdateWorkdayDto>()
                .ForMember(dest => dest.Hours, opt => opt.MapFrom(src => src.Hours));

            CreateMap<DeleteWorkdayByIdRequest, DeleteWorkdayDto>();                
        }
    }
}
