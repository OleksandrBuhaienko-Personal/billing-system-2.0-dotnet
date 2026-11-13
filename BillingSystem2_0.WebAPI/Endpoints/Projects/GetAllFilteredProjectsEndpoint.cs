using BillingSystem2_0.Domain.Filters.Base;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.WebApi.Models.Projects;
using FastEndpoints;
using Microsoft.AspNetCore.Mvc;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Projects
{
    public class GetAllFilteredProjectsEndpoint : Endpoint<BaseFilter, ProjectResponse[]>
    {
        public IProjectService ProjectService{ get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Get("api/projects");
            Roles("Acountant", "Admin");
            Description(d => d
            .WithTags("Projects")
            .WithSummary("Get all filtered projects!"));
        }

        public override async Task HandleAsync([Microsoft.AspNetCore.Mvc.FromQuery] BaseFilter filter, CancellationToken ct)
        {
            var filteredProjects = await ProjectService.GetAllFilteredAsync(filter);
            ProjectResponse[] filteredResponse = Mapper.Map<IEnumerable<ProjectResponse>>(filteredProjects).ToArray();
            await SendAsync(filteredResponse, cancellation: ct);
        }
    }
}
