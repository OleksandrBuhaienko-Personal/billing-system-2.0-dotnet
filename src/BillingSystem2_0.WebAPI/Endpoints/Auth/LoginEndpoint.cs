using BillingSystem2_0.Domain.Dto.Auth;
using BillingSystem2_0.Domain.Interfaces.Services.Auth;
using BillingSystem2_0.WebApi.Models.Auth;
using FastEndpoints;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Auth
{
    public class LoginEndpoint : Endpoint<LoginRequest, LoginResponse> 
    {
        public ILoginService LoginService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Post("api/login");
            AllowAnonymous();
            Description(d => d
            .WithTags("Login")
            .WithSummary("Login to the billing system"));
        }

        public async override Task HandleAsync(LoginRequest request, CancellationToken ct)
        {
            var loginDto = Mapper.Map<LoginDto>(request);
            string jwtToken = await LoginService.LoginAsync(loginDto);
            LoginResponse loginResponse = new();
            loginResponse.Token = jwtToken;
            await SendAsync(loginResponse, cancellation: ct);
        }
    }
}
