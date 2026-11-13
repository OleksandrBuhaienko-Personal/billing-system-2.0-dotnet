using FastEndpoints;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.Domain.Filters.Employees;
using Microsoft.AspNetCore.Mvc;
using IMapper = AutoMapper.IMapper;
using BillingSystem2_0.WebApi.Models.Shared;

namespace BillingSystem2_0.WebAPI.Endpoints.Employees
{
    public class GetAllFilteredEmployeesCountEndpoint : Endpoint<EmployeeFilter, ItemsCountResponse>
    {
        public IEmployeeService EmployeeService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;


        public override void Configure()
        {
            Get("/api/employees/count");
            AllowAnonymous();
            Description(d => d
            .WithTags("Employees count")
            .WithSummary("Get all filtered employees count!"));
        }

        public override async Task HandleAsync([Microsoft.AspNetCore.Mvc.FromQuery] EmployeeFilter filter, CancellationToken ct)
        {
            var countDto = await EmployeeService.GetAllFilteredCountAsync(filter);
            var response = Mapper.Map<ItemsCountResponse>(countDto);
            await SendAsync(response, cancellation: ct);
        }
    }
}