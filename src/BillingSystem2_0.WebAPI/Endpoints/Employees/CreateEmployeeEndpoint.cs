using BillingSystem2_0.Domain.Dto.Employees;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.WebApi.Models.Employees;
using FastEndpoints;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Employees
{
    public class CreateEmployeeEndpoint : Endpoint<CreateEmployeeRequest, EmployeeResponse>
    {
        public IEmployeeService EmployeeService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Post("/api/employees");
            Roles("Acountant", "Admin");
            Description(d => d
            .WithTags("Employees")
            .WithSummary("Create an Employee"));
        }

        public override async Task HandleAsync(CreateEmployeeRequest request, CancellationToken ct)
        {
            var employeeDto = Mapper.Map<CreateEmployeeDto>(request);
            var createdEmployee = await EmployeeService.CreateAsync(employeeDto);
            var response = Mapper.Map<EmployeeResponse>(createdEmployee);
            await SendAsync(response, cancellation: ct);
        }
    }
}
