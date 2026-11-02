using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.WebApi.Models.Projects;
using FastEndpoints;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Projects
{
    public class AddEmployeeToProjectEndpoint : Endpoint<AddEmployeeToProjectRequest, ProjectResponse>
    {
        public IProjectService ProjectService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Put("api/projects/{ProjectId}/employees/{EmployeeId}");
            Roles("Acountant", "Admin");
            Description(d => d
            .WithTags("Projects")
            .WithSummary("Add employee to project"));
        }

        public override async Task HandleAsync(AddEmployeeToProjectRequest request, CancellationToken ct)
        {
            var project = await ProjectService.AddEmployeeToProject(request.ProjectId, request.EmployeeId);
            var response = Mapper.Map<ProjectResponse>(project);
            await SendAsync(response, cancellation: ct);
        }
    }
}
