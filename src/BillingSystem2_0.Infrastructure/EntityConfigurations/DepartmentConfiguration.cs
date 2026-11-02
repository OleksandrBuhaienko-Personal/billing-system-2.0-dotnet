using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Infrastructure.Persistance.EntityConfigurations.Base;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace BillingSystem2_0.Infrastructure.Persistance.EntityConfigurations
{
    internal sealed class DepartmentConfiguration : BaseEntityConfiguration<Department>
    {
        public DepartmentConfiguration() : base("Departments")
        {}

        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.Property(e => e.Name)
                .HasMaxLength(50)
                .IsRequired();
        }
    }
}
