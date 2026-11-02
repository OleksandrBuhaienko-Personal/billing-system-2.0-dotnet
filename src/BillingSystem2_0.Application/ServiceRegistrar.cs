using BillingSystem2_0.Application.Services.Base;
using BillingSystem2_0.Application.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.Domain.Interfaces.Services.Base;
using BillingSystem2_0.Domain.Entities.Domain;

namespace BillingSystem2_0.Application
{
    public static class ServiceRegistrar
    {
        public static void AddBillingSystemServices(this IServiceCollection services, IConfiguration configuration)
        {
            //Generic Service
            services.AddScoped(typeof(IBaseEntityService<>), typeof(BaseEntityService<>));
            services.AddScoped(typeof(IBaseEntityService<Employee>), typeof(EmployeeService));
            services.AddScoped(typeof(IBaseEntityService<Department>), typeof(DepartmentService));
            services.AddScoped(typeof(IBaseEntityService<Project>), typeof(ProjectService));
            services.AddScoped(typeof(IBaseEntityService<Invoice>), typeof(InvoiceService));
            services.AddScoped(typeof(IBaseEntityService<User>), typeof(UserService));
            services.AddScoped(typeof(IBaseEntityService<Workday>), typeof(WorkdayService));


            ////Specific Services
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IInvoiceService, InvoiceService>();
            services.AddScoped<IProjectService, ProjectService>();
            services.AddScoped<IWorkdayService, WorkdayService>();
        }
    }
}
