using BillingSystem2_0.Domain.Dto.Projects;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.WebApi.Models.Projects;
using FastEndpoints;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Projects
{
    public class CreateProjectEndpoint : Endpoint<CreateProjectRequest, ProjectResponse>
    {
        public IProjectService ProjectService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Post("api/projects");
            Roles("Admin");
            Description(d => d
            .WithTags("Projects")
            .WithSummary("Create a project"));
        }

        public override async Task HandleAsync(CreateProjectRequest request, CancellationToken ct)
        {
            var projectDto = Mapper.Map<CreateProjectDto>(request);
            var createdProject = await ProjectService.CreateAsync(projectDto);
            var response = Mapper.Map<ProjectResponse>(createdProject);
            await SendAsync(response, cancellation: ct);
        }
    }
}
