using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;

namespace BillingSystem2_0.WebAPI.Extensions
{
    /// <summary>
    /// Development-only authentication shortcut so the API can be called from Swagger
    /// without a JWT. Requests that send an Authorization header still go through the
    /// normal JWT validation. Requests without one are treated as a built-in admin.
    /// Must never be registered outside Development (see Program.cs).
    /// </summary>
    public static class DevelopmentAuthExtensions
    {
        public const string BypassScheme = "DevBypass";
        private const string SelectorScheme = "DevBypassOrJwt";

        public static IServiceCollection AddDevelopmentAuthBypass(this IServiceCollection services)
        {
            services
                .AddAuthentication(options =>
                {
                    options.DefaultScheme = SelectorScheme;
                    options.DefaultAuthenticateScheme = SelectorScheme;
                    options.DefaultChallengeScheme = SelectorScheme;
                })
                .AddScheme<AuthenticationSchemeOptions, DevelopmentBypassAuthenticationHandler>(BypassScheme, _ => { })
                .AddPolicyScheme(SelectorScheme, SelectorScheme, options =>
                {
                    options.ForwardDefaultSelector = context =>
                        context.Request.Headers.ContainsKey("Authorization")
                            ? JwtBearerDefaults.AuthenticationScheme
                            : BypassScheme;
                });

            return services;
        }
    }

    internal sealed class DevelopmentBypassAuthenticationHandler
        : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        // Claim type used for roles by the API (see UseFastEndpoints in Program.cs).
        private const string RoleClaimType = "Roles";

        public DevelopmentBypassAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder)
            : base(options, logger, encoder)
        {
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, Guid.Empty.ToString()),
                new Claim(ClaimTypes.Email, "dev-bypass@billing.local"),
                new Claim(RoleClaimType, "Admin"),
                new Claim(RoleClaimType, "Acountant")
            };

            var identity = new ClaimsIdentity(claims, BypassSchemeName, ClaimTypes.Name, RoleClaimType);
            var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), BypassSchemeName);

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }

        private static string BypassSchemeName => DevelopmentAuthExtensions.BypassScheme;
    }
}
