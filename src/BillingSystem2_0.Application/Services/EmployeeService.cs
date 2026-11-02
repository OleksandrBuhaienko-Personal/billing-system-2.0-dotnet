using BillingSystem2_0.Application.Services.Base;
using BillingSystem2_0.Domain.Dto.Employees;
using BillingSystem2_0.Domain.Dto.Shared;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Filters.Employees;
using BillingSystem2_0.Domain.Interfaces.Repository;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.Domain.Interfaces.Services.Base;
using BillingSystem2_0.Domain.QueryBuilders;
using Microsoft.EntityFrameworkCore;

namespace BillingSystem2_0.Application.Services
{
    public class EmployeeService : BaseEntityService<Employee>, IEmployeeService
    {
        private readonly IBaseRepository<Employee> _employeeRepository;
        private readonly IBaseEntityService<Project> _projectService;
        private readonly IBaseEntityService<Department> _departmentService;

        public EmployeeService(
            IBaseRepository<Employee> employeeRepository,
            IBaseEntityService<Project> projectService,
            IBaseEntityService<Department> departmentService) : base(employeeRepository)
        {
            _employeeRepository = employeeRepository;
            _projectService = projectService;
            _departmentService = departmentService;
        }

        public async Task<IEnumerable<Employee>> GetAllFilteredAsync(EmployeeFilter filter)
        {
            var query = _employeeRepository
                .AsNoTracking()
                .Include(e => e.Project)
                .Include(e => e.Department)
                .AsQueryable();
            var queryBuilder = new EmployeeQueryBuilder(query, filter);
            query = queryBuilder.Apply();
            var result = await query.ToListAsync();
            return result;
        }


        public override async Task<Employee> GetByIdAsync(Guid id)
        {
            var entity = await _employeeRepository
                .AsNoTracking()
                .Include(e => e.Project)
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.Id == id);
            
            if (entity is null)
            {
                throw new NullReferenceException("The object is null!");
            }

            return entity;
        }

        public async Task<ItemsCountDto> GetAllFilteredCountAsync(EmployeeFilter filter)
        {
            var query = _employeeRepository
                .AsNoTracking()
                .AsQueryable();
            var queryBuilder = new EmployeeQueryBuilder(query, filter);
            query = queryBuilder.ApplyWithoutPagination();
            var result = await query.CountAsync();
            return new ItemsCountDto { Count = (ulong)result};
        }

        public async Task<Employee> CreateAsync(CreateEmployeeDto employeeDto)
        {
            var entity = await _employeeRepository.AsNoTracking().FirstOrDefaultAsync(e => e.Id == employeeDto.Id);
            if (entity != null)
            {
                throw new ArgumentException(nameof(employeeDto), 
                    "The object you requested to create is alreadt existing in the database!");
            }

            entity = new Employee();
            var project = await _projectService.GetByIdAsync(employeeDto.ProjectId);
            var department = await _departmentService.GetByIdAsync(employeeDto.DepartmentId);

            entity.UpdateDepartment(department);
            entity.UpdateProject(project);
            entity.ChangeName(employeeDto.FirstName, employeeDto.LastName);
            entity.ChangeSalary(employeeDto.Salary);

            var result = await _employeeRepository.AddAsync(entity);
            return result;
        }

        public async Task<Employee> UpdateAsync(UpdateEmployeeDto employeeDto)
        {
            var entity = await _employeeRepository.AsTracking().FirstOrDefaultAsync(e => e.Id == employeeDto.Id);
            if (entity == null)
            {
                throw new ArgumentException(nameof(employeeDto), $"The object is not existing in the database!");
            }

            var project = await _projectService.GetByIdAsync(employeeDto.ProjectId);
            var department = await _departmentService.GetByIdAsync(employeeDto.DepartmentId);
            
            entity.UpdateDepartment(department);
            entity.UpdateProject(project);
            entity.ChangeName(employeeDto.FirstName, employeeDto.LastName);
            entity.ChangeSalary(employeeDto.Salary);
           
            var result = await _employeeRepository.UpdateAsync(entity);
            return result;
        }
    }
}
