using BillingSystem2_0.Application;
using BillingSystem2_0.Infrastructure.Persistance;
using FastEndpoints;
using FastEndpoints.Swagger;
using BillingSystem2_0.Auth;
using BillingSystem2_0.WebAPI.Middlewares.GlobalExceptionHandler;
using BillingSystem2_0.Infrastructure.Aws.Messaging;
using BillingSystem2_0.Infrastructure.Aws.InvoiceGenerator;
using BillingSystem2_0.Infrastructure.Aws.Storage;
using BillingSystem2_0.WebAPI.Extensions;

namespace BillingSystem2_0.WebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //Add services to the container.
            //builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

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

            var app = builder.Build();

            app.UseCors(options =>
            {
                options.AllowAnyHeader();
                options.AllowAnyMethod();
                options.AllowAnyOrigin();
            });
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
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
