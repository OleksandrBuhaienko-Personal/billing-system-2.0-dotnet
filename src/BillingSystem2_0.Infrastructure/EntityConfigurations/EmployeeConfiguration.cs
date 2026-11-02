using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Infrastructure.Persistance.EntityConfigurations.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace BillingSystem2_0.Infrastructure.Persistance.EntityConfigurations
{
    internal sealed class EmployeeConfiguration : BaseEntityConfiguration<Employee>
    {
        public EmployeeConfiguration() : base("Employees"){}

        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.FirstName)
                .HasMaxLength(50)
                .IsRequired();
            builder.Property(e => e.LastName)
                .HasMaxLength(50)
                .IsRequired();
            builder.Property(e => e.Salary)
                .HasColumnType("decimal(15,2)")
                .IsRequired();

            // 1 - Many
            builder.HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.SetNull);

            builder.Property(e => e.DepartmentId);
            // Many - 1
            builder.HasMany(e => e.Workdays)
            .WithOne(w => w.Employee)
            .OnDelete(DeleteBehavior.Cascade);

            // Many - 1
            builder.HasMany(e => e.Invoices)
            .WithOne(i => i.Employee)
            .OnDelete(DeleteBehavior.SetNull);

            // 1 - Many
            builder.HasOne(e => e.Project)
            .WithMany(p => p.Employees)
            .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
