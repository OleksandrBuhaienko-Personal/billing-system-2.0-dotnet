using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Interfaces.Services.Base;
using BillingSystem2_0.WebApi.Models.Employees;
using FastEndpoints;
using Microsoft.AspNetCore.Mvc;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Employees
{
    public class DeleteEmployeeByIdEndpoint : Endpoint<DeleteEmployeeByIdRequest, EmployeeResponse>
    {
        public IBaseEntityService<Employee> EmployeeService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Delete("api/employees/{id}");
            Roles("Acountant", "Admin");
            Description(d => d
            .WithTags("Employees")
            .WithSummary("Delete an Employee by Id"));
        }

        public async override Task HandleAsync([FromRoute] DeleteEmployeeByIdRequest request, CancellationToken ct)
        {
            var deletedEmployee = await EmployeeService.DeleteAsync(request.Id);
            var response = Mapper.Map<EmployeeResponse>(deletedEmployee);
            await SendAsync(response, cancellation: ct);
        }
    }
}
