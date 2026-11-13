using BillingSystem2_0.Domain.Filters.Base;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.WebApi.Models.Departments;
using FastEndpoints;
using Microsoft.AspNetCore.Mvc;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Departments
{
    public class GetAllFilteredDepartmentsEndpoint : Endpoint<BaseFilter, DepartmentResponse[]>
    {
        public IDepartmentService DepartmentService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Get("api/departments");
            Roles("Acountant", "Admin");
            Description(d => d
            .WithTags("Departments")
            .WithSummary("Get all filtered departments!"));
        }

        public override async Task HandleAsync([Microsoft.AspNetCore.Mvc.FromQuery] BaseFilter filter, CancellationToken ct)
        {
            var filteredDepartments = await DepartmentService.GetAllFilteredAsync(filter);
            DepartmentResponse[] filteredResponse = Mapper.Map<IEnumerable<DepartmentResponse>>(filteredDepartments).ToArray();
            await SendAsync(filteredResponse, cancellation: ct);
        }
    }
}
