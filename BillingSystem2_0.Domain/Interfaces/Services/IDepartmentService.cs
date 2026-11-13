using BillingSystem2_0.Domain.Dto.Departments;
using BillingSystem2_0.Domain.Dto.Shared;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Filters.Base;
using BillingSystem2_0.Domain.Interfaces.Services.Base;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BillingSystem2_0.Domain.Interfaces.Services
{
    public interface IDepartmentService : IBaseEntityService<Department>
    {
        Task<Department> CreateAsync(CreateDepartmentDto departmentDto);
        Task<IEnumerable<Department>> GetAllFilteredAsync(BaseFilter filter);
        Task<Department> UpdateAsync(UpdateDepartmentDto departmentDto);
        Task<Department> AddEmployeeToDepartment(Guid departmentId, Guid employeeId);
        Task<ItemsCountDto> GetAllFilteredCountAsync(BaseFilter filter);
    }
}
