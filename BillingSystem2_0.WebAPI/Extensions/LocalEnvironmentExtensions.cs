using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BillingSystem2_0.WebAPI.Extensions
{
    /// <summary>
    /// Local-development helpers that project configuration values into process
    /// environment variables so the AWS SDK and other env-var-driven tooling can
    /// pick them up without extra machine setup. These are intended to run only
    /// in the Development environment; existing process environment variables
    /// always win, and missing files or keys are treated as no-ops.
    /// </summary>
    public static class LocalEnvironmentExtensions
    {
        /// <summary>
        /// Loads the environment-specific appsettings file (appsettings.{ENV}.json)
        /// and sets each resulting configuration key as a process environment
        /// variable, but only when that variable is not already set. A pre-existing
        /// environment variable always takes precedence. When <paramref name="configuration"/>
        /// is a <see cref="ConfigurationManager"/>, the same JSON file is also added
        /// to the live configuration with reload-on-change enabled.
        /// </summary>
        public static IServiceCollection ConfigureLocalEnvironmentVariables(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var environmentName =
                Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Development";

            var fileName = $"appsettings.{environmentName}.json";
            var filePath = Path.Combine(AppContext.BaseDirectory, fileName);
            if (!File.Exists(filePath))
            {
                filePath = Path.Combine(Directory.GetCurrentDirectory(), fileName);
            }

            if (!File.Exists(filePath))
            {
                return services;
            }

            var environmentConfiguration = new ConfigurationBuilder()
                .AddJsonFile(filePath, optional: true, reloadOnChange: true)
                .Build();

            foreach (var pair in environmentConfiguration.AsEnumerable())
            {
                if (pair.Value is null)
                {
                    continue;
                }

                if (Environment.GetEnvironmentVariable(pair.Key) is null)
                {
                    Environment.SetEnvironmentVariable(pair.Key, pair.Value);
                }
            }

            if (configuration is ConfigurationManager configurationManager)
            {
                configurationManager.AddJsonFile(filePath, optional: true, reloadOnChange: true);
            }

            return services;
        }

        /// <summary>
        /// Reads the "Aws" configuration section and exposes it to the AWS SDK via
        /// environment variables for local development. When a profile is configured
        /// the SSO/shared-profile variables are set; otherwise it falls back to any
        /// existing AWS_PROFILE and finally to "default". A configured region is
        /// mirrored into AWS_REGION/AWS_DEFAULT_REGION. No network calls are made.
        /// </summary>
        public static IServiceCollection ConfigureLocalAwsEnvironment(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var awsSection = configuration.GetSection("Aws");

            var profile = awsSection["Profile"];
            if (!string.IsNullOrWhiteSpace(profile))
            {
                Environment.SetEnvironmentVariable("AWS_PROFILE", profile);
                Environment.SetEnvironmentVariable("AWS_DEFAULT_PROFILE", profile);
                Environment.SetEnvironmentVariable("AWS_SDK_LOAD_CONFIG_FILE", "true");
            }
            else
            {
                var existingProfile =
                    Environment.GetEnvironmentVariable("AWS_PROFILE")
                    ?? Environment.GetEnvironmentVariable("AWS_DEFAULT_PROFILE")
                    ?? "default";
                Environment.SetEnvironmentVariable("AWS_PROFILE", existingProfile);
                Environment.SetEnvironmentVariable("AWS_DEFAULT_PROFILE", existingProfile);
            }

            var region = awsSection["Region"];
            if (!string.IsNullOrWhiteSpace(region))
            {
                Environment.SetEnvironmentVariable("AWS_REGION", region);
                Environment.SetEnvironmentVariable("AWS_DEFAULT_REGION", region);
            }

            return services;
        }
    }
}
