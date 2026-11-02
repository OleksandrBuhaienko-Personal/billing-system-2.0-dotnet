using BillingSystem2_0.Domain.Entities.Domain;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BillingSystem2_0.Domain.Interfaces.Services.Identity
{
    public interface IRoleService
    {
        Task<Role> CreateRoleAsync(string roleName);
        Task AssignRoleToUserAsync(Guid userId, string roleName);
        List<string> GetUserRoles(Guid userId);
    }
}
