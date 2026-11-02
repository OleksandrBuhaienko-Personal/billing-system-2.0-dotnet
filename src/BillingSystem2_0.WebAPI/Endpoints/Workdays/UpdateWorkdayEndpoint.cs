using BillingSystem2_0.Domain.Dto.Workdays;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.WebApi.Models.Workdays;
using FastEndpoints;
using IMapper = AutoMapper.IMapper;


namespace BillingSystem2_0.WebAPI.Endpoints.Workdays
{
    public class UpdateWorkdayEndpoint : Endpoint<UpdateWorkdayRequest, WorkdayResponse>
    {
        public IWorkdayService WorkdayService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Put("api/workdays/id");
            AllowAnonymous();
            Description(d => d
            .WithDescription("Workdays")
            .WithSummary("Update workday"));
        }

        public override async Task HandleAsync(UpdateWorkdayRequest request, CancellationToken ct)
        {
            var workdayDto = Mapper.Map<UpdateWorkdayDto>(request);
            var updatedWorkday = await WorkdayService.UpdateAsync(workdayDto);
            var workdayResponse = Mapper.Map<WorkdayResponse>(updatedWorkday);
            await SendAsync(workdayResponse, cancellation: ct);
        }
    }
}
