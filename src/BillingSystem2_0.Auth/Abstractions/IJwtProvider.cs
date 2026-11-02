using BillingSystem2_0.Domain.Entities.Domain;

namespace BillingSystem2_0.Auth.Abstractions
{
    public interface IJwtProvider
    {
        string Generate(User user);
    }
}
