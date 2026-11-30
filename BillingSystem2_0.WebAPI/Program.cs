using BillingSystem2_0.Application;
using BillingSystem2_0.Auth;
using BillingSystem2_0.Infrastructure.Persistance;
using BillingSystem2_0.WebAPI.Extensions;
using BillingSystem2_0.WebAPI.Middlewares.GlobalExceptionHandler;
using FastEndpoints;
using FastEndpoints.Swagger;

namespace BillingSystem2_0.WebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Swagger is provided by FastEndpoints (NSwag): SwaggerDocument() in
            // ServiceRegistrar and UseSwaggerGen() below. Swashbuckle was removed because
            // it also served /swagger and described GET filters as request bodies.

            // Local-only: project configuration into environment variables and
            // configure the AWS SDK profile/region for Development runs.
            if (builder.Environment.IsDevelopment())
            {
                builder.Services.ConfigureLocalEnvironmentVariables(builder.Configuration);
                builder.Services.ConfigureLocalAwsEnvironment(builder.Configuration);
            }

            //Adding custom extension methods for adding services to our application
            builder.Services.AddDbAndRepositoryServices(builder.Configuration);
            builder.Services.AddBillingSystemServices(builder.Configuration);
            builder.Services.AddWebAPIServices(builder.Configuration);
            builder.Services.AddAuth(builder.Configuration);
            //builder.Services.RegisterLambdaFunction(builder.Configuration);

            // Development only: call the API from Swagger without a JWT.
            // Registered after AddAuth so it can set the default authentication scheme.
            var useAuthBypass = builder.Environment.IsDevelopment()
                && builder.Configuration.GetValue("Auth:DevBypass", false);
            if (useAuthBypass)
            {
                builder.Services.AddDevelopmentAuthBypass();
            }

            var app = builder.Build();

            if (useAuthBypass)
            {
                app.Logger.LogWarning("Auth:DevBypass is ON. Requests without an Authorization header run as an admin. Development only.");
            }

            if (app.Environment.IsDevelopment())
            {
                app.SeedDevelopmentDataAsync().GetAwaiter().GetResult();
            }

            app.UseCors(options =>
            {
                options.AllowAnyHeader();
                options.AllowAnyMethod();
                options.AllowAnyOrigin();
            });
            app.UseMiddleware<GlobalExceptionHandler>();

            // Local runs may use the http-only URL, where there is no https port to redirect to.
            if (!app.Environment.IsDevelopment())
            {
                app.UseHttpsRedirection();
            }

            

            app.UseAuthentication()
               .UseAuthorization()
               .UseFastEndpoints(c => c.Security.RoleClaimType = "Roles")
               .UseSwaggerGen();

            //app.MapControllers();
            app.Run();
        }
    }
}
