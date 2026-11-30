using FastEndpoints;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.Domain.Filters.Employees;
using Microsoft.AspNetCore.Mvc;
using BillingSystem2_0.WebApi.Models.Employees;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Employees
{
    public class GetAllFilteredEmployeesEndpoint : Endpoint<EmployeeFilter, EmployeeResponse[]>
    {
        public IEmployeeService EmployeeService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Get("/api/employees");
            Roles("Acountant", "Admin");
            Description(d => d
            .WithTags("Employees")
            .WithSummary("Get all filtered employees!"));
        }

        public override async Task HandleAsync([Microsoft.AspNetCore.Mvc.FromQuery] EmployeeFilter filter, CancellationToken ct)
        {
            var filteredEmployees = await EmployeeService.GetAllFilteredAsync(filter);
            EmployeeResponse[] filteredResponse = Mapper.Map<IEnumerable<EmployeeResponse>>(filteredEmployees).ToArray();
            await SendAsync(filteredResponse, cancellation: ct);
        }
    }
}