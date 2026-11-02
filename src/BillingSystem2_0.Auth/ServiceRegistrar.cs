using BillingSystem2_0.Auth.OptionsSetup;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Auth.Abstractions;
using BillingSystem2_0.Auth.Authentication;
using FastEndpoints.Security;
using BillingSystem2_0.Domain.Interfaces.Services.Auth;
using BillingSystem2_0.Auth.Services;
using BillingSystem2_0.Domain.Interfaces.Services.Identity;


namespace BillingSystem2_0.Auth
{
    public static class ServiceRegistrar
    {
        public static void AddAuth(this IServiceCollection services, IConfiguration configuration)
        {
            var jwtOptions = new JwtOptions();
            var jwtOptionsSetup = new JwtOptionsSetup(configuration);
            jwtOptionsSetup.Configure(jwtOptions);

            services.AddAuthenticationJwtBearer(s => s.SigningKey = jwtOptions.SecretKey)
                .AddAuthorization();

            services.AddScoped<ILoginService, LoginService>();
            services.AddScoped<IRegisterService, RegisterService>();
            services.AddScoped<IJwtProvider, JwtProvider>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped(typeof(PasswordHasher<User>));
            services.AddScoped<IPasswordService, PasswordService>();


            services.ConfigureOptions<JwtOptionsSetup>();
            services.ConfigureOptions<JwtBearerOptionsSetup>();
        }
    }
}
