using BillingSystem2_0.Domain.Filters.Base;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.WebApi.Models.Shared;
using FastEndpoints;
using Microsoft.AspNetCore.Mvc;
using IMapper = AutoMapper.IMapper;


namespace BillingSystem2_0.WebAPI.Endpoints.Projects
{
    public class GetAllFilteredProjectsCountEndpoint : Endpoint<BaseFilter, ItemsCountResponse>
    {
        public IProjectService ProjectService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;
        public override void Configure()
        {
            Get("/api/projects/count");
            AllowAnonymous();
            Description(d => d
            .WithTags("Projects count")
            .WithSummary("Get all filtered projects count!"));
        }

        public override async Task HandleAsync([Microsoft.AspNetCore.Mvc.FromQuery] BaseFilter filter, CancellationToken ct)
        {
            var countDto = await ProjectService.GetAllFilteredCountAsync(filter);
            var response = Mapper.Map<ItemsCountResponse>(countDto);
            await SendAsync(response, cancellation: ct);
        }
    }
}
