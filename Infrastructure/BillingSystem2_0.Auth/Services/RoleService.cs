using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Interfaces.Repository;
using BillingSystem2_0.Domain.Interfaces.Services.Identity;
using System.Data;

namespace BillingSystem2_0.Auth.Services
{
    public class RoleService : IRoleService
    {
        private readonly IBaseRepository<Role> _roleRepository;
        private readonly IBaseRepository<UserRole> _userRoleRepository;
        private readonly IBaseRepository<User> _userRepository;

        public RoleService(IBaseRepository<Role> roleRepository, IBaseRepository<UserRole> userRoleRepository, IBaseRepository<User> userRepository)
        {
            _roleRepository = roleRepository;
            _userRoleRepository = userRoleRepository;
            _userRepository = userRepository;
        }

        public async Task<Role> CreateRoleAsync(string roleName)
        {
            var role = new Role(roleName);
            role = await _roleRepository.AddAsync(role);
            return role;
        }

        public async Task AssignRoleToUserAsync(Guid userId, string roleName)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            var roles = _roleRepository.AsTracking();
            var requestedRole = roles.FirstOrDefault(r => r.Name == roleName);

            if (requestedRole == null)
            {
                throw new ArgumentException(nameof(roleName), $"Role with the name {roleName} doesn't exists");
            }

            var userRole = new UserRole
            {
                UserId = userId,
                RoleId = requestedRole.Id
            };

            await _userRoleRepository.AddAsync(userRole, false);
        }

        //<string>
        public List<string> GetUserRoles(Guid userId)
        {
            var roles = _userRoleRepository
                                .AsNoTracking()
                                .Where(ur => ur.UserId == userId)
                                .Select(ur => ur.Role.Name)
                                .ToList();
            return roles;
        }
    }
}
