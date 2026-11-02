using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Interfaces.Services.Base;
using BillingSystem2_0.WebApi.Models.Departments;
using FastEndpoints;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Departments
{
    public class GetDepartmentByIdEndpoint : Endpoint<GetDepartmentByIdRequest, DepartmentResponse>
    {
        public IBaseEntityService<Department> DepartmentService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;
        
        public override void Configure()
        {
            Roles("Acountant", "Admin");
            Get("api/departments/Id");
            Description(d => d
            .WithTags("Departments")
            .WithSummary("Get department by id"));
        }

        public override async Task HandleAsync(GetDepartmentByIdRequest request, CancellationToken ct)
        {
            var department = await DepartmentService.GetByIdAsync(request.Id);
            var response = Mapper.Map<DepartmentResponse>(department);
            await SendAsync(response, cancellation: ct);
        }
    }
}
