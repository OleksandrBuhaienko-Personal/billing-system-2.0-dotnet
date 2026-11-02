using BillingSystem2_0.Domain.Entities.Domain;
using Microsoft.AspNetCore.Identity;

namespace BillingSystem2_0.Application.Services
{
    public class PasswordService
    {
        private readonly PasswordHasher<User> _passwordHasher;

        public PasswordService(PasswordHasher<User> passwordHasher)
        {
            _passwordHasher = passwordHasher;
        }

        public string HashPassword(User user, string password)
        {
            return _passwordHasher.HashPassword(user, password);
        }

        public bool VerifyPassword(User user, string hashedPassword, string providedPassword)
        {
            var verificationResult = _passwordHasher.VerifyHashedPassword(user, hashedPassword, providedPassword);
            return verificationResult == PasswordVerificationResult.Success;
        }
    }
}
