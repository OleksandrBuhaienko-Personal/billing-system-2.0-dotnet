using BillingSystem2_0.Domain.Dto.Departments;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.WebApi.Models.Departments;
using FastEndpoints;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Departments
{
    public class UpdateDepartmentEndpoint : Endpoint<UpdateDepartmentRequest, DepartmentResponse>
    {
        public IDepartmentService DepartmentService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Roles("Admin");
            Put("api/departments");
            Description(d => d
            .WithTags("Departments")
            .WithSummary("Update department"));
        }

        public override async Task HandleAsync(UpdateDepartmentRequest request, CancellationToken ct)
        {
            var departmentDto = Mapper.Map<UpdateDepartmentDto>(request);
            var updatedDepartment = await DepartmentService.UpdateAsync(departmentDto);
            var response = Mapper.Map<DepartmentResponse>(updatedDepartment);
            await SendAsync(response, cancellation: ct);
        }
    }
}
