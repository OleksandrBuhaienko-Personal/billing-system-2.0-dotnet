using BillingSystem2_0.Domain.Filters.Users;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.WebApi.Models.Users;
using FastEndpoints;
using Microsoft.AspNetCore.Mvc;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Users
{
    public class GetAllFilteredUsersEndpoint : Endpoint<UserFilter, UserResponse[]>
    {
        public IUserService UserService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Get("api/users");
            Roles("Acountant", "Admin");
            Description(d => d
            .WithTags("Users")
            .WithSummary("Get all filtered users!"));
        }

        public override async Task HandleAsync([Microsoft.AspNetCore.Mvc.FromQuery] UserFilter filter, CancellationToken ct)
        {
            var filteredUsers = await UserService.GetAllFilteredAsync(filter);
            UserResponse[] filteredResponse = Mapper.Map<IEnumerable<UserResponse>>(filteredUsers).ToArray();
            await SendAsync(filteredResponse, cancellation: ct);
        }
    }
}
