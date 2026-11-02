using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Interfaces.Services.Base;
using BillingSystem2_0.WebApi.Models.Users;
using FastEndpoints;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Users
{
    public class GetUserByIdEndpoint : Endpoint<GetUserByIdRequest, UserResponse>
    {
        public IBaseEntityService<User> UserService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Get("api/users/id");
            Roles("Admin");
            Description(d => d
            .WithTags("Users")
            .WithSummary("Get user by id"));
        }

        public override async Task HandleAsync(GetUserByIdRequest request, CancellationToken ct)
        {
            var user = await UserService.GetByIdAsync(request.Id);
            var response = Mapper.Map<UserResponse>(user);
            await SendAsync(response, cancellation: ct);
        }
    }
}
