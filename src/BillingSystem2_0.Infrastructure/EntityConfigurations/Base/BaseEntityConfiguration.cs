using BillingSystem2_0.Domain.Entities.BaseEntities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillingSystem2_0.Infrastructure.Persistance.EntityConfigurations.Base
{
    internal class BaseEntityConfiguration<T> : IEntityTypeConfiguration<T> where T : BaseEntity
    {
        private readonly string _tableName = "";

        public BaseEntityConfiguration(string tableName)
        {
            _tableName = tableName;
        }

        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id)
                .ValueGeneratedNever();
            builder.Property(e => e.CreatedAt)
                .HasDefaultValueSql("NOW()");
            builder.Ignore(e => e.IsDeleted);
            builder.ToTable(_tableName);
        }
    }
}
