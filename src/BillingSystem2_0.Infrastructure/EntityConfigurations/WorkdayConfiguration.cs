using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Infrastructure.Persistance.EntityConfigurations.Base;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillingSystem2_0.Infrastructure.Persistance.EntityConfigurations
{
    internal sealed class WorkdayConfiguration : BaseEntityConfiguration<Workday>
    {
        public WorkdayConfiguration() : base("Workdays"){}

        public void Configure(EntityTypeBuilder<Workday> builder)
        {
            builder.Property(e => e.Date).IsRequired();
            builder.Property(e => e.Hours).IsRequired();
            builder.HasOne(e => e.Employee).
                WithMany().
                HasForeignKey(e => e.EmployeeId);

        }
    }
}
