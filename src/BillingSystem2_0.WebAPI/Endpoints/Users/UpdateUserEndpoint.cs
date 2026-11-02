using BillingSystem2_0.Domain.Dto.Users;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.WebApi.Models.Users;
using FastEndpoints;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Users
{
    public class UpdateUserEndpoint : Endpoint<UpdateUserRequest, UserResponse>
    {
        public IUserService UserService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Put("api/users/");
            Roles("Admin");
            Description(d => d
            .WithTags("Users")
            .WithSummary("Update user"));
        }

        public override async Task HandleAsync(UpdateUserRequest request, CancellationToken ct)
        {
            var userDto = Mapper.Map<UpdateUserDto>(request);
            var updatedUser = await UserService.UpdateAsync(userDto);
            var response = Mapper.Map<UserResponse>(updatedUser);
            await SendAsync(response, cancellation: ct);
        }
    }
}
