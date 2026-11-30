using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Infrastructure.Persistance.EntityConfigurations.Base;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillingSystem2_0.Infrastructure.Persistance.EntityConfigurations
{
    internal sealed class RoleConfiguration : BaseEntityConfiguration<Role>
    {
        public RoleConfiguration() : base("Roles") { }

        public void Configure(EntityTypeBuilder<Role> builder)
        {
            base.Configure(builder);

            builder.Property(e => e.Name)
                .HasMaxLength(50)
                .IsRequired();

            //Many to many 

            builder.HasMany(e => e.UserRoles)
                .WithOne(e => e.Role)
                .HasForeignKey(e => e.RoleId);
        }
    }
}
