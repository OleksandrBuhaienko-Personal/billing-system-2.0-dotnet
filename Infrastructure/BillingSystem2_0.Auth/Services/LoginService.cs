using BillingSystem2_0.Auth.Abstractions;
using BillingSystem2_0.Domain.Dto.Auth;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Filters.Users;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.Domain.Interfaces.Services.Auth;

namespace BillingSystem2_0.Auth.Services
{
    internal sealed class LoginService : ILoginService
    {
        private readonly IUserService _userService;
        private readonly IJwtProvider _jwtProvider;
        private readonly IPasswordService _passwordService;

        public LoginService(
            IUserService userService,
            IPasswordService passwordService,
            IJwtProvider jwtProvider)
        {
            _userService = userService;
            _passwordService = passwordService;
            _jwtProvider = jwtProvider;
        }

        public async Task<string> LoginAsync(LoginDto loginDto)
        {
            var userFilter = new UserFilter();
            userFilter.Email = loginDto.Email;
            var users = await _userService.GetAllFilteredAsync(userFilter);
            var user = users.FirstOrDefault();
            if (user is null)
            {
                throw new ArgumentException(nameof(loginDto), "Invalid credentials");
            }
            var isPasswordVerified = await _passwordService.VerifyPasswordAsync(user, loginDto.Password);
            if (!isPasswordVerified)
            {
                throw new ArgumentException(nameof(loginDto), "Invalid credentials");
            }
            string token = _jwtProvider.Generate(user);
            return token;
        }
    }
}
