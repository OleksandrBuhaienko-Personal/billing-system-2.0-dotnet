using BillingSystem2_0.Domain.Entities.BaseEntities;
using System.Collections.Generic;
using System;

namespace BillingSystem2_0.Domain.Entities.Domain
{
    public class Role : BaseEntity
    {
        public string Name { get; private set; }

        // Navigation property for the many-to-many relationship
        public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

        public Role() : base() { }

        public Role(string name) : base()
        {
            UpdateName(name);
        }

        public void UpdateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentNullException(nameof(name), "Role name cannot be null or empty.");
            }
            Name = name;
        }
    }
}
