using BillingSystem2_0.Domain.Dto.Employees;
using BillingSystem2_0.Domain.Dto.Shared;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Filters.Employees;
using BillingSystem2_0.Domain.Interfaces.Services.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BillingSystem2_0.Domain.Interfaces.Services
{
    public interface IEmployeeService : IBaseEntityService<Employee>
    {
        Task<IEnumerable<Employee>> GetAllFilteredAsync(EmployeeFilter filter);
        Task<ItemsCountDto> GetAllFilteredCountAsync(EmployeeFilter filter);
        Task<Employee> UpdateAsync(UpdateEmployeeDto employeeDto);
        Task<Employee> CreateAsync(CreateEmployeeDto employeeDto);
    }
}
