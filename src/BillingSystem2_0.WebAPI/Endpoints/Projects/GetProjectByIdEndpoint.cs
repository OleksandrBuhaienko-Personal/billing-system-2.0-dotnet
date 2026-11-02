using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Interfaces.Services.Base;
using BillingSystem2_0.WebApi.Models.Projects;
using FastEndpoints;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Projects
{
    public class GetProjectByIdEndpoint : Endpoint<GetProjectByIdRequest, ProjectResponse>
    {
        public IBaseEntityService<Project> ProjectService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Get("api/projects/id");
            Roles("Acountant", "Admin");
            Description(d => d
            .WithTags("Projects")
            .WithSummary("Get project by id"));
        }

        public override async Task HandleAsync(GetProjectByIdRequest request, CancellationToken ct)
        {
            var project = await ProjectService.GetByIdAsync(request.Id);
            var response = Mapper.Map<ProjectResponse>(project);
            await SendAsync(response, cancellation: ct);
        }
    }
}
