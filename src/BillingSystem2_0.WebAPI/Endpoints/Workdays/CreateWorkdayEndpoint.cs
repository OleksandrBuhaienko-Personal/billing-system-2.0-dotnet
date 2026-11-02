using BillingSystem2_0.Domain.Dto.Workdays;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.WebApi.Models.Workdays;
using FastEndpoints;
using IMapper = AutoMapper.IMapper;


namespace BillingSystem2_0.WebAPI.Endpoints.Workdays
{
    public class CreateWorkdayEndpoint : Endpoint<CreateWorkdayRequest, WorkdayResponse>
    {
        public IWorkdayService WorkdayService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Post("api/employees/EmployeeId/workdays");
            AllowAnonymous();
            Description(d => d
            .WithTags("Workdays")
            .WithSummary("Create a workday"));
        }

        public override async Task HandleAsync(CreateWorkdayRequest request, CancellationToken ct)
        {
            var createDto = Mapper.Map<CreateWorkdayDto>(request);
            var createdWorkday = await WorkdayService.CreateAsync(createDto);
            var response = Mapper.Map<WorkdayResponse>(createdWorkday);
            await SendAsync(response, cancellation: ct);
        }
    }
}
