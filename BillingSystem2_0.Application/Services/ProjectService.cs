using BillingSystem2_0.Application.QueryBuilders;
using BillingSystem2_0.Application.Services.Base;
using BillingSystem2_0.Domain.Dto.Projects;
using BillingSystem2_0.Domain.Dto.Shared;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Filters.Base;
using BillingSystem2_0.Domain.Interfaces.Repository;
using BillingSystem2_0.Domain.Interfaces.Services;
using Microsoft.EntityFrameworkCore;

namespace BillingSystem2_0.Application.Services
{
    public class ProjectService : BaseEntityService<Project>, IProjectService
    {
        private readonly IBaseRepository<Project> _projectRepository;
        private readonly IBaseRepository<Employee> _employeeRepository;
        public ProjectService(
            IBaseRepository<Project> projectRepository, 
            IBaseRepository<Employee> employeeRepository) : base(projectRepository)
        {
            _projectRepository = projectRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<Project> CreateAsync(CreateProjectDto projectDto)
        {
            ArgumentNullException.ThrowIfNull(projectDto);
            var isExists = _projectRepository.AsNoTracking().Any(d => d.Name == projectDto.Name);
            if (isExists)
            {
                throw new NullReferenceException($"Project with name: {projectDto.Name} is already exists!");
            }
            var newProject = new Project(projectDto.Name);
            return await _projectRepository.AddAsync(newProject);
        }

        public async Task<IEnumerable<Project>> GetAllFilteredAsync(BaseFilter filter)
        {
            var queryBuilder = new ProjectQueryBuilder(_projectRepository.AsNoTracking(), filter);
            var query = queryBuilder.Apply();
            var result = await query.ToListAsync();
            return result;
        }

        public async Task<ItemsCountDto> GetAllFilteredCountAsync(BaseFilter filter)
        {
            var query = _projectRepository
                .AsNoTracking()
                .AsQueryable();
            var queryBuilder = new ProjectQueryBuilder(query, filter);
            query = queryBuilder.ApplyWithoutPagination();
            var result = await query.CountAsync();
            return new ItemsCountDto { Count = (ulong)result };
        }

        public async Task<Project> AddEmployeeToProject(Guid projectId, Guid employeeId)
        {
            if (projectId == Guid.Empty)
            {
                throw new ArgumentException(nameof(projectId), "The argument is incorrect!");
            }
            if (employeeId == Guid.Empty)
            {
                throw new ArgumentException(nameof(employeeId), "The argument is incorrect!");
            }

            var actualProject = await _projectRepository.GetByIdAsync(projectId);
            var actualEmployee = await _employeeRepository.GetByIdAsync(employeeId);
            if (actualEmployee != null)
            {
                var employees = _employeeRepository.AsTracking().Where(e => e.ProjectId == actualProject.Id);
                actualProject.AddEmployees(employees.ToList());
                actualProject.AddEmployee(actualEmployee);
                await _employeeRepository.UpdateAsync(actualEmployee);
            }
            return actualProject;
            //TODO: Add checking for null for actual project 
        }

        public async Task<Project> UpdateAsync(UpdateProjectDto projectDto)
        {
            var entity = await _projectRepository.AsTracking().FirstOrDefaultAsync(e => e.Id == projectDto.Id);
            if (entity == null) 
            {
                throw new ArgumentException(nameof(projectDto), $"The object is not existing in the database!");
            }

            entity.ChangeProjectName(projectDto.Name);

            var result = await _projectRepository.UpdateAsync(entity);
            return result;
        }
    }
}
