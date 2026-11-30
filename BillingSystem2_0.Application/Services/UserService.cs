using BillingSystem2_0.Application.QueryBuilders;
using BillingSystem2_0.Application.Services.Base;
using BillingSystem2_0.Domain.Dto.Users;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Filters.Users;
using BillingSystem2_0.Domain.Interfaces.Repository;
using BillingSystem2_0.Domain.Interfaces.Services;
using Microsoft.EntityFrameworkCore;

namespace BillingSystem2_0.Application.Services
{
    public class UserService : BaseEntityService<User>, IUserService
    {
        private readonly IBaseRepository<User> _userRepository;
        public UserService(IBaseRepository<User> userRepository) : base(userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> CreateAsync(CreateUserDto userDto)
        {
            var entity = await _userRepository.AsTracking().FirstOrDefaultAsync(e => e.Email == userDto.Email);
            if (entity != null)
            {
                throw new ArgumentException(nameof(userDto), $"The object is already existing in the database!");
            }

            var newUser = new User(userDto.Email, userDto.PasswordHash);
            var result = await _userRepository.AddAsync(newUser);
            return result;
        }

        public async Task<IEnumerable<User>> GetAllFilteredAsync(UserFilter filter)
        {
            var queryBuilder = new UserQueryBuilder(_userRepository.AsNoTracking(), filter);
            var query = queryBuilder.Apply();
            var result = await query.ToListAsync();
            return result;
        }

        public async Task<User> UpdateAsync(UpdateUserDto userDto)
        {
            var entity = await _userRepository.AsTracking().FirstOrDefaultAsync(e => e.Id == userDto.Id);
            if (entity == null)
            {
                throw new ArgumentException(nameof(userDto), $"The object is not existing in the database!");
            }

            entity.UpdatePasswordHash(userDto.PasswordHash);

            var result = await _userRepository.UpdateAsync(entity);
            return result;
        }
    }
}
