using BillingSystem2_0.Domain.Entities.BaseEntities;
using System;
using System.Collections.Generic;

namespace BillingSystem2_0.Domain.Entities.Domain
{
    public class User : BaseEntity
    {
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

        public User() : base() { }
        public User(string email, string password) : base()
        {
            UpdateEmail(email);
            UpdatePasswordHash(password);
        }

        public void UpdateEmail(string email)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentNullException(nameof(email), $"{ToString()} - Argument is empty or null!");
            }
            Email = email;
        }

        public void UpdatePasswordHash(string passwordHash)
        {
            if (string.IsNullOrEmpty(passwordHash) || string.IsNullOrWhiteSpace(passwordHash))
            {
                throw new ArgumentNullException(nameof(passwordHash), $"{ToString()} - Argument is empty!");
            }
            PasswordHash = passwordHash;
        }
    }
}
