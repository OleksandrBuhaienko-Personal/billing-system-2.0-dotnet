using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Infrastructure.Persistance.EntityConfigurations.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillingSystem2_0.Infrastructure.Persistance.EntityConfigurations
{
    internal sealed class InvoiceConfiguration : BaseEntityConfiguration<Invoice>
    {
        public InvoiceConfiguration() : base("Invoices")
        {
        }

        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.HasOne(e => e.Employee).WithMany().HasForeignKey(e => e.EmployeeId);
            builder.Property(e => e.DocumentUrl)
                .HasMaxLength(150);
            builder.HasIndex(e => e.DocumentUrl)
                .IsUnique()
                .HasFilter("\"DocumentUrl\" IS NOT NULL");
            builder.Property(e => e.MonthOfCreating).IsRequired();
            builder.Property(e => e.YearOfCreating).IsRequired();
        }
    }
}
