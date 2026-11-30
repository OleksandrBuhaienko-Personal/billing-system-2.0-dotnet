using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Interfaces.Services.Auth;
using BillingSystem2_0.Domain.Shared;
using BillingSystem2_0.Infrastructure.Persistance.Data;
using Microsoft.EntityFrameworkCore;

namespace BillingSystem2_0.WebAPI.Extensions
{
    /// <summary>
    /// Development-only sample data so the API can be tried right after the database is
    /// created. Each table is filled only while it is empty, so restarting never
    /// duplicates rows. Switch off with "Seed:Enabled": false.
    /// </summary>
    public static class DevelopmentDataSeeder
    {
        public static async Task SeedDevelopmentDataAsync(this WebApplication app)
        {
            if (!app.Environment.IsDevelopment() || !app.Configuration.GetValue("Seed:Enabled", false))
            {
                return;
            }

            using var scope = app.Services.CreateScope();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
                .CreateLogger("DevelopmentDataSeeder");

            try
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var passwords = scope.ServiceProvider.GetRequiredService<IPasswordService>();
                var password = app.Configuration["Seed:Password"] ?? "Passw0rd!";

                await SeedUsersAsync(db, passwords, password, logger);
                var employees = await SeedEmployeesAsync(db, logger);
                await SeedWorkdaysAsync(db, employees, logger);
                await SeedInvoicesAsync(db, employees, logger);
            }
            catch (Exception ex)
            {
                // Never block the API from starting because sample data failed.
                logger.LogWarning(ex, "Development data seeding was skipped. Is the database created and migrated?");
            }
        }

        private static async Task SeedUsersAsync(
            AppDbContext db, IPasswordService passwords, string password, ILogger logger)
        {
            if (await db.Set<Role>().AnyAsync() || await db.Users.AnyAsync())
            {
                return;
            }

            var admin = new Role("Admin");
            var accountant = new Role(DomainConstants.DefaultRoleName);
            var adminUser = new User("admin@billing.local", passwords.HashPassword(password));
            var accountantUser = new User("accountant@billing.local", passwords.HashPassword(password));

            db.Set<Role>().AddRange(admin, accountant);
            db.Users.AddRange(adminUser, accountantUser);
            db.Set<UserRole>().AddRange(
                new UserRole { UserId = adminUser.Id, RoleId = admin.Id },
                new UserRole { UserId = accountantUser.Id, RoleId = accountant.Id });

            await db.SaveChangesAsync();
            logger.LogInformation("Seeded 2 roles and 2 users (admin@billing.local, accountant@billing.local).");
        }

        private static async Task<List<Employee>> SeedEmployeesAsync(AppDbContext db, ILogger logger)
        {
            if (await db.Employees.AnyAsync() || await db.Departments.AnyAsync() || await db.Projects.AnyAsync())
            {
                return await db.Employees.ToListAsync();
            }

            var engineering = new Department("Engineering");
            var finance = new Department("Finance");
            var billing = new Project("Billing Platform");
            var website = new Project("Company Website");

            var employees = new List<Employee>
            {
                new("Anna", "Kovalenko", 4200m, engineering, billing),
                new("Ben", "Miller", 3800m, engineering, website),
                new("Clara", "Novak", 3500m, finance, billing)
            };

            db.Departments.AddRange(engineering, finance);
            db.Projects.AddRange(billing, website);
            db.Employees.AddRange(employees);

            await db.SaveChangesAsync();
            logger.LogInformation("Seeded 2 departments, 2 projects and 3 employees.");
            return employees;
        }

        private static async Task SeedWorkdaysAsync(AppDbContext db, List<Employee> employees, ILogger logger)
        {
            if (employees.Count == 0 || await db.Workdays.AnyAsync())
            {
                return;
            }

            var workdays = new List<Workday>();
            var day = DateTime.UtcNow.Date;
            var added = 0;

            // The last five working days for every employee; every third day has overtime.
            while (added < 5)
            {
                day = day.AddDays(-1);
                if (day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
                {
                    continue;
                }

                var hours = added % 3 == 2 ? 10 : 8;
                workdays.AddRange(employees.Select(e => new Workday(day, hours, e.Id)));
                added++;
            }

            db.Workdays.AddRange(workdays);
            await db.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} workdays.", workdays.Count);
        }

        private static async Task SeedInvoicesAsync(AppDbContext db, List<Employee> employees, ILogger logger)
        {
            if (employees.Count < 2 || await db.Invoices.AnyAsync())
            {
                return;
            }

            var withDocument = new Invoice(employees[0].Id);
            withDocument.ChangeDocumentUrl("https://example.local/invoices/sample-invoice.pdf");
            var pending = new Invoice(employees[1].Id);

            db.Invoices.AddRange(withDocument, pending);
            await db.SaveChangesAsync();
            logger.LogInformation("Seeded 2 invoices (one with a document url, one still pending).");
        }
    }
}
