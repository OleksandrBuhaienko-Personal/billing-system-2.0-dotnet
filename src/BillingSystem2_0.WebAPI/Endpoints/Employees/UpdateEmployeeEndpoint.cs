using BillingSystem2_0.Domain.Dto.Employees;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.WebApi.Models.Employees;
using FastEndpoints;

using IMapper = AutoMapper.IMapper;


namespace BillingSystem2_0.WebAPI.Endpoints.Employees
{
    public class UpdateEmployeeEndpoint : Endpoint<UpdateEmployeeRequest, EmployeeResponse>
    {
        public IEmployeeService EmployeeService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Put("api/employees/");
            Roles("Acountant", "Admin");
            Description(d => d
            .WithTags("Employees")
            .WithSummary("Update an Employee"));
        }

        public override async Task HandleAsync(UpdateEmployeeRequest request, CancellationToken ct)
        {
            var employeeDto = Mapper.Map<UpdateEmployeeDto>(request);
            Employee updatedEmployee = await EmployeeService.UpdateAsync(employeeDto);
            EmployeeResponse response = Mapper.Map<EmployeeResponse>(updatedEmployee);
            await SendAsync(response, cancellation: ct);
        }
    }
}
