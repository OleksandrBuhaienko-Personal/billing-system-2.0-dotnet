using BillingSystem2_0.Domain.Dto.Projects;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.WebApi.Models.Projects;
using FastEndpoints;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Projects
{
    public class UpdateProjectEndpoint : Endpoint<UpdateProjectRequest, ProjectResponse>
    {
        public IProjectService ProjectService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Put("api/projects/");
            Roles("Admin");
            Description(d => d
            .WithTags("Projects")
            .WithSummary("Update project"));
        }

        public override async Task HandleAsync(UpdateProjectRequest request, CancellationToken ct)
        {
            var projectDto = Mapper.Map<UpdateProjectDto>(request);
            var updatedProject = await ProjectService.UpdateAsync(projectDto);
            var response = Mapper.Map<ProjectResponse>(updatedProject);
            await SendAsync(response, cancellation: ct);
        }

    }
}
