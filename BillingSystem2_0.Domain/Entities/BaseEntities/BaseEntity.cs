using System;

namespace BillingSystem2_0.Domain.Entities.BaseEntities
{
    public abstract class BaseEntity
    {
        public Guid Id { get; } = Guid.NewGuid();
        public DateTime CreatedAt { get; }
        public DateTime? DeletedAt { get; private set; } = null;
        public bool IsDeleted => DeletedAt.HasValue;

        protected BaseEntity()
        {
            CreatedAt = DateTime.UtcNow;
        }

        public override string ToString()
        {
            return $"Name: {nameof(this.GetType)}, Id: {Id}";
        }

        public void MarkAsDeleted()
        {
            DeletedAt = DateTime.UtcNow;
        }
    }
}
