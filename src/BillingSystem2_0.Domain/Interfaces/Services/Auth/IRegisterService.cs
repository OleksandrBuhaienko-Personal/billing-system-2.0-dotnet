using System.Threading.Tasks;

namespace BillingSystem2_0.Domain.Interfaces.Services.Auth
{
    public interface IRegisterService
    {
        Task<string> RegisterNewUser(string email, string password);
    }
}
