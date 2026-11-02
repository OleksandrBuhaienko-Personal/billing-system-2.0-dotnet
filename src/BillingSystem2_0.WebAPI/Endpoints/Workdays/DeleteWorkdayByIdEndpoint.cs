using BillingSystem2_0.Domain.Dto.Workdays;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.WebApi.Models.Workdays;
using FastEndpoints;
using IMapper = AutoMapper.IMapper;


namespace BillingSystem2_0.WebAPI.Endpoints.Workdays
{
    public class DeleteWorkdayByIdEndpoint : Endpoint<DeleteWorkdayByIdRequest, WorkdayResponse>
    {
        public IWorkdayService WorkdayService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Delete("api/workdays/{id}");
            AllowAnonymous();
            Description(d => d
            .WithDescription("Workdays")
            .WithSummary("Delete workday by id"));
        }

        public override async Task HandleAsync(DeleteWorkdayByIdRequest request, CancellationToken ct)
        {
            var deleteWorkdayDto = Mapper.Map<DeleteWorkdayDto>(request);
            var deletedWorkday = await WorkdayService.DeleteAsync(deleteWorkdayDto);
            var workdayResponse = Mapper.Map<WorkdayResponse>(deletedWorkday);
            await SendAsync(workdayResponse, cancellation: ct);
        }
    }
}
