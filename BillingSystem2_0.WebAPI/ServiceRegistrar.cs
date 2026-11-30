using BillingSystem2_0.WebApi.Models.Validators;
using BillingSystem2_0.WebAPI.MappingProfiles;
using FastEndpoints;
using FastEndpoints.Swagger;
using BillingSystem2_0.WebAPI.Middlewares.GlobalExceptionHandler;
using BillingSystem2_0.Infrastructure.InvoiceGeneration;
using BillingSystem2_0.Infrastructure.Aws.Messaging;
using BillingSystem2_0.Infrastructure.Aws.Storage;

namespace BillingSystem2_0.WebAPI
{
    public static class ServiceRegistrar
    {
        public static void AddWebAPIServices(this IServiceCollection services, IConfiguration configuration)
        {
            //AutoMapper injection
            services.AddAutoMapper(typeof(EmployeeMappingProfile));
            services.AddAutoMapper(typeof(DepartmentMappingProfile));
            services.AddAutoMapper(typeof(ProjectMappingProfile));
            services.AddAutoMapper(typeof(InvoiceMappingProfile));
            services.AddAutoMapper(typeof(WorkdayMappingProfile));
            services.AddAutoMapper(typeof(UserMappingProfile));
            services.AddAutoMapper(typeof(LoginMappingProfile));
            services.AddAutoMapper(typeof(SharedMappingProfile));
            //Validation injection
            services.AddValidation();
            //Logging and exception handler injection
            services.AddLogging();
            services.AddTransient<GlobalExceptionHandler>();
            //FastEndpoints injection
            services.AddFastEndpoints(x => x.IncludeAbstractValidators = true);

            services.AddAutoMapper(typeof(LoginMappingProfile));
            // Register the Swagger document once: calling SwaggerDocument() twice
            // registers two documents named "v1" and breaks document generation.
            services.SwaggerDocument(o =>
            {
                o.EnableJWTBearerAuth = false;
                o.DocumentSettings = s =>
                {
                    s.Title = "Billing System API";
                    s.Version = "v1";
                };
            });
            //Invoice generation injection
            services.AddInvoiceGenerationService(configuration);
            //Injecting aws services
            services.AddAWSLambdaHosting(LambdaEventSource.HttpApi);
            services.AddAwsSqsMessaging(configuration);
            services.AddAwsS3Storage(configuration);
            //Adding Cors
            services.AddCors();
            //
        }
    }
}
