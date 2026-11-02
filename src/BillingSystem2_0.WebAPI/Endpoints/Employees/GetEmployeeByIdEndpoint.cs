using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Interfaces.Services.Base;
using BillingSystem2_0.WebApi.Models.Employees;
using FastEndpoints;
using Microsoft.AspNetCore.Mvc;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Employees
{
    public class GetEmployeeByIdEndpoint : Endpoint<GetEmployeeByIdRequest, EmployeeResponse> 
    {
        public IBaseEntityService<Employee> EmployeeService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Get("api/employees/{id}");
            Roles("Acountant", "Admin");
            Description(d => d
            .WithTags("Employees")
            .WithSummary("GetById"));
        }

        public async override Task HandleAsync([FromRoute] GetEmployeeByIdRequest request, CancellationToken ct)
        {
            var employee = await EmployeeService.GetByIdAsync(request.Id);
            var response = Mapper.Map<EmployeeResponse>(employee);
            await SendAsync(response, cancellation: ct);
        }
    }
}
