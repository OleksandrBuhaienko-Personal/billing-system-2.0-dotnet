using BillingSystem2_0.Domain.Dto.Auth;
using System.Threading.Tasks;

namespace BillingSystem2_0.Domain.Interfaces.Services.Auth
{
    public interface ILoginService
    {
        Task<string> LoginAsync(LoginDto loginDto);
    }
}
