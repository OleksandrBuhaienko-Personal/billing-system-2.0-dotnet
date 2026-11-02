using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Interfaces.Services.Base;
using BillingSystem2_0.WebApi.Models.Users;
using FastEndpoints;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Users
{
    public class DeleteUserByIdEndpoint : Endpoint<DeleteUserByIdRequest, UserResponse>
    {
        public IBaseEntityService<User> UserService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Delete("api/users/id");
            Roles("Admin");
            Description(d => d
            .WithTags("Users")
            .WithSummary("Delete user by id"));
        }

        public override async Task HandleAsync(DeleteUserByIdRequest request, CancellationToken ct)
        {
            var deletedUser = await UserService.DeleteAsync(request.Id);
            var userResponse = Mapper.Map<UserResponse>(deletedUser);
            await SendAsync(userResponse, cancellation: ct);
        }
    }
}
