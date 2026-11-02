using Amazon;
using Amazon.S3;
using BillingSystem2_0.Infrastructure.Aws.Storage.Interfaces;
using BillingSystem2_0.Infrastructure.Aws.Storage.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace BillingSystem2_0.Infrastructure.Aws.Storage
{
    public static class ServiceRegistrar
    {
        public static IServiceCollection AddAwsS3Storage(this IServiceCollection services, IConfiguration configuration)
        {
            var config = new StorageConfig();
            services.Configure<StorageConfig>(configuration.GetSection("Storage"));
            services.AddSingleton<IAmazonS3>(sp =>
            {
                var storageConfig = sp.GetRequiredService<IOptions<StorageConfig>>().Value;
                var config = new AmazonS3Config
                {
                    RegionEndpoint = RegionEndpoint.GetBySystemName(storageConfig.Region)
                };
                return new AmazonS3Client(config);
            });
            services.AddScoped<IStorageService, AwsS3InvoicesStorageService>();

            return services;
        }
    }
}
