using BillingSystem2_0.Domain.Interfaces.Repository;
using BillingSystem2_0.Infrastructure.Persistance.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using BillingSystem2_0.Infrastructure.Persistance.Data;


namespace BillingSystem2_0.Infrastructure.Persistance
{
    public static class ServiceRegistrar
    {
        public static void AddDbAndRepositoryServices(this IServiceCollection services, IConfiguration configuration)
        {
            //Database configuration
            services.AddDbContext<AppDbContext>(opt => opt
                .UseNpgsql(configuration
                .GetConnectionString("BillingSystemDbConnectionString")));

            //Generic Repository
            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
        }
    }
}
