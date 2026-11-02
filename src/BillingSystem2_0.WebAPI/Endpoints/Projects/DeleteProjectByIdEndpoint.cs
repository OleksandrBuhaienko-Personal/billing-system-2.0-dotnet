using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Interfaces.Services.Base;
using BillingSystem2_0.WebApi.Models.Projects;
using FastEndpoints;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Projects
{
    public class DeleteProjectByIdEndpoint : Endpoint<DeleteProjectByIdRequest, ProjectResponse>
    {
        public IBaseEntityService<Project> ProjectService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Delete("api/projects/id");
            Roles("Admin");
            Description(d => d
            .WithTags("Projects")
            .WithSummary("Delete project by id"));
        }

        public override async Task HandleAsync(DeleteProjectByIdRequest request, CancellationToken ct)
        {
            var deletedProject = await ProjectService.DeleteAsync(request.Id);
            var projectResponse = Mapper.Map<ProjectResponse>(deletedProject);
            await SendAsync(projectResponse, cancellation: ct);
        }
    }
}
