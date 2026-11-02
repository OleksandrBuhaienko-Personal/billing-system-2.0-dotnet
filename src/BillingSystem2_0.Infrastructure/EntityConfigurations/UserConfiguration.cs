using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Infrastructure.Persistance.EntityConfigurations.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillingSystem2_0.Infrastructure.Persistance.EntityConfigurations
{
    internal sealed class UserConfiguration : BaseEntityConfiguration<User>
    {
        public UserConfiguration() : base("Users"){}

        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(e => e.Email)
               .HasMaxLength(50)
               .IsRequired();

            builder.Property(e => e.PasswordHash)
                .HasColumnName("PasswordHash")
                .HasMaxLength(150)
                .IsRequired();

            builder.HasMany(e => e.UserRoles)
                .WithOne(e => e.User)
                .HasForeignKey(ur => ur.UserId);
        }
    }
}
