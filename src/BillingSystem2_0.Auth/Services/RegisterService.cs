using BillingSystem2_0.Auth.Abstractions;
using BillingSystem2_0.Domain.Dto.Users;
using BillingSystem2_0.Domain.Filters.Users;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.Domain.Interfaces.Services.Auth;
using BillingSystem2_0.Domain.Interfaces.Services.Identity;
using BillingSystem2_0.Domain.Shared;

namespace BillingSystem2_0.Auth.Services
{
    public class RegisterService : IRegisterService
    {
        private readonly IJwtProvider _jwtProvider;
        private readonly IUserService _userService;
        private readonly IPasswordService _passwordService;
        private readonly IRoleService _roleService;

        public RegisterService(IUserService userService, IJwtProvider jwtProvider, IPasswordService passwordService, IRoleService roleService)
        {
            _userService = userService;
            _jwtProvider = jwtProvider;
            _passwordService = passwordService;
            _roleService = roleService;
        }

        public async Task<string> RegisterNewUser(string email, string password)
        {
            var userFilter = new UserFilter();
            userFilter.Email = email;
            var users = await _userService.GetAllFilteredAsync(userFilter);
            var user = users.FirstOrDefault();
            if (user is not null)
            {
                throw new ArgumentException(nameof(user), "User is already exists");
            }
            var createUserDto = new CreateUserDto();
            createUserDto.Email = email;
            createUserDto.PasswordHash = _passwordService.HashPassword(password);
            var createdUser = await _userService.CreateAsync(createUserDto);
           // await _passwordService.UpdatePasswordAsync(createdUser.Id, password);
            await _roleService.AssignRoleToUserAsync(createdUser.Id, DomainConstants.DefaultRoleName);
            string token = _jwtProvider.Generate(createdUser);
            return token;
        }
    }
}
