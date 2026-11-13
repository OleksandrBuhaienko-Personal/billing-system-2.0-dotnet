using BillingSystem2_0.Domain.Filters.Workdays;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.WebApi.Models.Shared;
using FastEndpoints;
using Microsoft.AspNetCore.Mvc;
using IMapper = AutoMapper.IMapper;


namespace BillingSystem2_0.WebAPI.Endpoints.Workdays
{
    public class GetAllFilteredWorkdaysCountEndpoint : Endpoint<WorkdayFilter, ItemsCountResponse>
    {
        public IWorkdayService WorkdayService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;


        public override void Configure()
        {
            Get("/api/workdays/count");
            AllowAnonymous();
            Description(d => d
            .WithTags("Workdays")
            .WithSummary("Get all filtered workdays count!"));
        }

        public override async Task HandleAsync([Microsoft.AspNetCore.Mvc.FromQuery] WorkdayFilter filter, CancellationToken ct)
        {
            var countDto = await WorkdayService.GetAllFilteredCountAsync(filter);
            var response = Mapper.Map<ItemsCountResponse>(countDto);
            await SendAsync(response, cancellation: ct);
        }
    }
}
