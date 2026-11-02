using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.WebApi.Models.Departments;
using FastEndpoints;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Departments
{
    public class AddEmployeeToDepartmentEndpoint : Endpoint<AddEmployeeToDepartmentRequest, DepartmentResponse>
    {
        public IDepartmentService DepartmentService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Put("api/departments/{DepartmentId}/employees/{EmployeeId}");
            Roles("Acountant", "Admin");
            Description(d => d
            .WithTags("Departments")
            .WithSummary("Add employee to department"));
        }

        public override async Task HandleAsync(AddEmployeeToDepartmentRequest request, CancellationToken ct)
        {
            var department = await DepartmentService.AddEmployeeToDepartment(request.DepartmentId, request.EmployeeId);
            var response = Mapper.Map<DepartmentResponse>(department);
            await SendAsync(response, cancellation: ct);
        }
    }
}
