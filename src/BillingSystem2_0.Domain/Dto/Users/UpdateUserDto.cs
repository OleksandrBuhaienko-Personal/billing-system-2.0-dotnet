using System;

namespace BillingSystem2_0.Domain.Dto.Users
{
    public class UpdateUserDto
    {
        public Guid Id { get; set; }
        public string PasswordHash { get; set; }
    }
}
