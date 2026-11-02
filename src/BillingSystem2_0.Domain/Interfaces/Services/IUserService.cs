using BillingSystem2_0.Domain.Dto.Users;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Filters.Users;
using BillingSystem2_0.Domain.Interfaces.Services.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BillingSystem2_0.Domain.Interfaces.Services
{
    public interface IUserService : IBaseEntityService<User>
    {
        Task<IEnumerable<User>> GetAllFilteredAsync(UserFilter filter);
        Task<User> UpdateAsync(UpdateUserDto userDto);
        Task<User> CreateAsync(CreateUserDto userDto);

    }
}
