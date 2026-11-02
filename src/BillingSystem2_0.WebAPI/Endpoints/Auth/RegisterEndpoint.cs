using BillingSystem2_0.Domain.Interfaces.Services.Auth;
using BillingSystem2_0.WebApi.Models.Auth;
using BillingSystem2_0.WebApi.Models.Users;
using FastEndpoints;

namespace BillingSystem2_0.WebAPI.Endpoints.Auth
{
    public class RegisterEndpoint : Endpoint<CreateUserRequest, RegisterResponse>
    {
        public IRegisterService RegisterService { get; set; } = null!;

        public override void Configure()
        {
            Post("api/register");
            AllowAnonymous();
            Description(d => d
            .WithTags("Registration")
            .WithSummary("Register account"));
        }

        public async override Task HandleAsync(CreateUserRequest request, CancellationToken ct)
        {
            string jwtToken = await RegisterService.RegisterNewUser(request.Email, request.Password);
            RegisterResponse response = new();
            response.Token = jwtToken;
            await SendAsync(response, cancellation: ct);
        }
    }
}
