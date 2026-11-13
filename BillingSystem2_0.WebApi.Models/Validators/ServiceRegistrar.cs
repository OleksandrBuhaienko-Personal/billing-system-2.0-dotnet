using BillingSystem2_0.WebApi.Models.Validators.Employees;
using BillingSystem2_0.WebApi.Models.Validators.Users;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace BillingSystem2_0.WebApi.Models.Validators
{
    public static class ServiceRegistrar
    {
        public static IServiceCollection AddValidation(this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly(), ServiceLifetime.Singleton, includeInternalTypes: true);
            return services;
        }
    }
}
