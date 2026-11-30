using BillingSystem2_0.Domain.Dto.Projects;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Filters.Base;
using BillingSystem2_0.Domain.Interfaces.Services.Base;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using BillingSystem2_0.Domain.Dto.Shared;

namespace BillingSystem2_0.Domain.Interfaces.Services
{
    public interface IProjectService : IBaseEntityService<Project>
    {
        Task<Project> CreateAsync(CreateProjectDto projectDto);
        Task<IEnumerable<Project>> GetAllFilteredAsync(BaseFilter filter);
        Task<Project> UpdateAsync(UpdateProjectDto projectDto);
        Task<Project> AddEmployeeToProject(Guid projectId, Guid employeeId);
        Task<ItemsCountDto> GetAllFilteredCountAsync(BaseFilter filter);
    }
}
