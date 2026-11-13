using AutoMapper;
using BillingSystem2_0.Domain.Dto.Projects;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.WebApi.Models.Projects;

namespace BillingSystem2_0.WebAPI.MappingProfiles
{
    public class ProjectMappingProfile : Profile
    {
        public ProjectMappingProfile()
        {
            CreateMap<Project, ProjectResponse>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name ?? ""));
            CreateMap<CreateProjectRequest, CreateProjectDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name ?? ""));
            CreateMap<UpdateProjectRequest, UpdateProjectDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name ?? ""));
        }
    }
}
