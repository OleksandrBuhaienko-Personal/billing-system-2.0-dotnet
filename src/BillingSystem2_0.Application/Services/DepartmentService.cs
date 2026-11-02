using BillingSystem2_0.Application.QueryBuilders;
using BillingSystem2_0.Application.Services.Base;
using BillingSystem2_0.Domain.Dto.Departments;
using BillingSystem2_0.Domain.Dto.Shared;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Filters.Base;
using BillingSystem2_0.Domain.Interfaces.Repository;
using BillingSystem2_0.Domain.Interfaces.Services;
using Microsoft.EntityFrameworkCore;

namespace BillingSystem2_0.Application.Services
{
    public class DepartmentService : BaseEntityService<Department>, IDepartmentService
    {
        private readonly IBaseRepository<Department> _departmentRepository;
        private readonly IBaseRepository<Employee> _employeeRepository;

        public DepartmentService(
            IBaseRepository<Department> departmentRepository
            , IBaseRepository<Employee> employeeRepository) : base(departmentRepository)
        {
            _departmentRepository = departmentRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<Department> CreateAsync(CreateDepartmentDto departmentDto)
        {
            ArgumentNullException.ThrowIfNull(departmentDto);
            var isExists = _departmentRepository.AsNoTracking().Any(d => d.Name == departmentDto.Name);
            if (isExists) 
            {
                throw new NullReferenceException($"Department with name: {departmentDto.Name} is already exists!"); 
            }
            var newDepartment = new Department(departmentDto.Name);
            return await _departmentRepository.AddAsync(newDepartment);
        }

        public async Task<IEnumerable<Department>> GetAllFilteredAsync(BaseFilter filter)
        {
            var queryBuilder = new DepartmentQueryBuilder(_departmentRepository.AsNoTracking(), filter);
            var query = queryBuilder.Apply();
            var result = await query.ToListAsync();
            return result;
        }

        public async Task<ItemsCountDto> GetAllFilteredCountAsync(BaseFilter filter)
        {
            var query = _departmentRepository
                .AsNoTracking()
                .AsQueryable();
            var queryBuilder = new DepartmentQueryBuilder(query, filter);
            query = queryBuilder.ApplyWithoutPagination();
            var result = await query.CountAsync();
            return new ItemsCountDto { Count = (ulong)result };
        }

        public async Task<Department> AddEmployeeToDepartment(Guid departmentId, Guid employeeId)
        {
            if (departmentId == Guid.Empty)
            {
                throw new ArgumentException(nameof(departmentId), "The argument is incorrect!");
            }
            if (employeeId == Guid.Empty)
            {
                throw new ArgumentException(nameof(employeeId), "The argument is incorrect!");
            }

            var actualDepartment = await _departmentRepository.GetByIdAsync(departmentId);
            var actualEmployee = await _employeeRepository.GetByIdAsync(employeeId);
            if (actualEmployee != null)
            {
                actualDepartment.AddEmployee(actualEmployee);
                await _employeeRepository.UpdateAsync(actualEmployee);
            }
            return actualDepartment;
            //TODO: Add checking for null for actual department 
        }

        public async Task<Department> UpdateAsync(UpdateDepartmentDto departmentDto)
        {
            var entity = await _departmentRepository.AsTracking().FirstOrDefaultAsync(e => e.Id == departmentDto.Id);
            if (entity == null)
            {
                throw new ArgumentException(nameof(departmentDto), $"The object is not existing in the database!");
            }

            entity.ChangeDepartmentName(departmentDto.Name);

            var result = await _departmentRepository.UpdateAsync(entity);
            return result;
        }
    }
}
