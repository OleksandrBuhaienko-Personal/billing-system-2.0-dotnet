using BillingSystem2_0.Infrastructure.Aws.InvoiceGenerator.Handlers;
using BillingSystem2_0.Infrastructure.Aws.InvoiceGenerator.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using BillingSystem2_0.Infrastructure.Aws.Storage;
using BillingSystem2_0.Infrastructure.Persistance;
using BillingSystem2_0.Infrastructure.InvoiceGeneration;
using BillingSystem2_0.Application;

namespace BillingSystem2_0.Infrastructure.Aws.InvoiceGenerator
{
    public static class ServiceRegistrar
    {
        public static IServiceCollection RegisterLambdaFunction(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbAndRepositoryServices(configuration);
            services.AddInvoiceGenerationService(configuration);
            services.AddBillingSystemServices(configuration);
            services.AddAwsS3Storage(configuration);

            services.AddScoped<ISqsMessageHandler, SqsMessageHandler>();
            return services;
        }
    }
}
