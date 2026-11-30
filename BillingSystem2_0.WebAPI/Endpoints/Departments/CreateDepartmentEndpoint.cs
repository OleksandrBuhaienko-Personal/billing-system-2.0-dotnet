using BillingSystem2_0.WebApi.Models.Departments;
using FastEndpoints;
using BillingSystem2_0.Domain.Interfaces.Services;
using IMapper = AutoMapper.IMapper;
using BillingSystem2_0.Domain.Dto.Departments;

namespace BillingSystem2_0.WebAPI.Endpoints.Departments
{
    public class CreateDepartmentEndpoint : Endpoint<CreateDepartmentRequest, DepartmentResponse>
    {
        public IDepartmentService DepartmentService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Post("api/departments");
            Roles("Admin");
            Description(d => d
            .WithTags("Departments")
            .WithSummary("Create a department"));
        }

        public override async Task HandleAsync(CreateDepartmentRequest request, CancellationToken ct)
        {
            var departmentDto = Mapper.Map<CreateDepartmentDto>(request);
            var createdDepartment = await DepartmentService.CreateAsync(departmentDto);
            var response = Mapper.Map<DepartmentResponse>(createdDepartment);
            await SendAsync(response, cancellation: ct);
        }
    }
}
