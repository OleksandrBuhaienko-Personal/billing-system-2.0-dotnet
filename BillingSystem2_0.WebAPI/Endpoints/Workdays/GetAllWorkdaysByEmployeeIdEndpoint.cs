using BillingSystem2_0.Domain.Filters.Workdays;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.WebApi.Models.Workdays;
using FastEndpoints;
using Microsoft.AspNetCore.Mvc;
using IMapper = AutoMapper.IMapper;


namespace BillingSystem2_0.WebAPI.Endpoints.Workdays
{
    public class GetAllWorkdaysByEmployeeIdEndpoint : Endpoint<WorkdayFilter, WorkdayResponse[]>
    {
        public IWorkdayService WorkdayService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Get("api/employees/EmployeeId/workdays");
            AllowAnonymous();
            Description(d => d
            .WithTags("Workdays")
            .WithSummary("Get all workdays by employee Id!"));
        }

        public override async Task HandleAsync([Microsoft.AspNetCore.Mvc.FromQuery] WorkdayFilter filter, CancellationToken ct)
        {
            var filteredWorkdays = await WorkdayService.GetAllFilteredAsync(filter);
            WorkdayResponse[] filteredResponse = Mapper.Map<IEnumerable<WorkdayResponse>>(filteredWorkdays).ToArray();
            await SendAsync(filteredResponse, cancellation: ct);
        }
    }
}
