using BillingSystem2_0.Domain.Entities.Domain;
using System;
using System.Threading.Tasks;

namespace BillingSystem2_0.Domain.Interfaces.Services.Auth
{
    public interface IPasswordService
    {
        string HashPassword(string password);
        Task<bool> VerifyPasswordAsync(Guid userId, string password);
        Task UpdatePasswordAsync(Guid userId, string password);
        Task<bool> VerifyPasswordAsync(User user, string password);

    }
}
