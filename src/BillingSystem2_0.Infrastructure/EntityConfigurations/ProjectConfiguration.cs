using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Infrastructure.Persistance.EntityConfigurations.Base;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillingSystem2_0.Infrastructure.Persistance.EntityConfigurations
{
    internal sealed class ProjectConfiguration : BaseEntityConfiguration<Project>
    {
        public ProjectConfiguration() : base("Projects") {}

        public void Configure(EntityTypeBuilder<Project> builder)
        {
            builder.Property(e => e.Name)
                .HasMaxLength(50)
                .IsRequired();
        }
    }
}
