using BillingSystem2_0.Domain.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QuestPDF.Infrastructure;

namespace BillingSystem2_0.Infrastructure.InvoiceGeneration
{
    public static class ServiceRegistrar
    {
        public static void AddInvoiceGenerationService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IInvoiceGenerationService, InvoiceGenerationService>();
            QuestPDF.Settings.License = LicenseType.Community;
        }
    }
}
