using Amazon;
using Amazon.SQS;
using BillingSystem2_0.Domain.Interfaces.Services.Messaging;
using BillingSystem2_0.Infrastructure.Aws.Messaging.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BillingSystem2_0.Infrastructure.Aws.Messaging
{
    public static class ServiceRegistrar
    {
        public static IServiceCollection AddAwsSqsMessaging(this IServiceCollection services, IConfiguration configuration)
        {
            var config = new MailingConfig();
            configuration.GetSection("Messaging").Bind(config);
            services.AddSingleton(x => { return config; });
            services.AddScoped(x =>
            {
                return new AmazonSQSClient(config.AwsAccessKey, config.AwsSecretAccessKey, RegionEndpoint.EUNorth1);
            });
            services.AddScoped<IMessagingService, AwsSqsMessagingService>();

            return services;
        }
    }
}
