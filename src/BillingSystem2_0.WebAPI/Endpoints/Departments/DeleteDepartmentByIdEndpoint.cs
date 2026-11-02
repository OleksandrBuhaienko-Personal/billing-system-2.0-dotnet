using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Interfaces.Services.Base;
using BillingSystem2_0.WebApi.Models.Departments;
using FastEndpoints;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Departments
{
    public class DeleteDepartmentByIdEndpoint : Endpoint<DeleteDepartmentByIdRequest, DepartmentResponse>
    {
        public IBaseEntityService<Department> DepartmentService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Delete("api/departments/id");
            Roles("Admin");
            Description(d => d
            .WithTags("Departments")
            .WithSummary("Delete department by id"));
        }

        public override async Task HandleAsync(DeleteDepartmentByIdRequest request, CancellationToken ct)
        {
            var deletedDepartment = await DepartmentService.DeleteAsync(request.Id);
            var departmentResponse = Mapper.Map<DepartmentResponse>(deletedDepartment);
            await SendAsync(departmentResponse, cancellation: ct);
        }
    }
}
