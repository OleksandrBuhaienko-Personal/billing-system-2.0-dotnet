using BillingSystem2_0.Application.QueryBuilders;
using BillingSystem2_0.Application.Services.Base;
using BillingSystem2_0.Domain.Dto.Shared;
using BillingSystem2_0.Domain.Dto.Workdays;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Filters.Workdays;
using BillingSystem2_0.Domain.Interfaces.Repository;
using BillingSystem2_0.Domain.Interfaces.Services;
using Microsoft.EntityFrameworkCore;

namespace BillingSystem2_0.Application.Services
{
    public class WorkdayService : BaseEntityService<Workday>, IWorkdayService
    {
        private readonly IBaseRepository<Workday> _workdayRepository;

        public WorkdayService(IBaseRepository<Workday> workdayRepository) : base(workdayRepository)
        {
            _workdayRepository = workdayRepository;
        }

        public async Task<IEnumerable<Workday>> GetAllFilteredAsync(WorkdayFilter filter)
        {
            var queryBuilder = new WorkdayQueryBuilder(_workdayRepository.AsNoTracking(), filter);
            var query = queryBuilder.Apply();
            var result = await query.ToListAsync();
            return result;
        }

        public async Task<ItemsCountDto> GetAllFilteredCountAsync(WorkdayFilter filter)
        {
            var query = _workdayRepository
                .AsNoTracking()
                .AsQueryable();
            var queryBuilder = new WorkdayQueryBuilder(query, filter);
            query = queryBuilder.ApplyWithoutPagination();
            var result = await query.CountAsync();
            return new ItemsCountDto { Count = (ulong)result };
        }

        public async Task<Workday> CreateAsync(CreateWorkdayDto workdayDto)
        {
            workdayDto.Date = workdayDto.Date.Date;
            var isExists = await _workdayRepository.AsNoTracking()
                .AnyAsync(e => e.Date == workdayDto.Date && e.EmployeeId == workdayDto.EmployeeId);

            if (isExists)
            {
                throw new ArgumentException(nameof(workdayDto), $"The object is already existing in the database!");
            }
            var workday = new Workday(
                workdayDto.Date,
                workdayDto.Hours,
                workdayDto.EmployeeId);

            var result = await _workdayRepository.AddAsync(workday);
            return result;
        }
        public async Task<Workday> UpdateAsync(UpdateWorkdayDto workdayDto)
        {
            var entity = await _workdayRepository.AsTracking().FirstOrDefaultAsync(e => e.Id == workdayDto.Id);

            if (entity == null)
            {
                throw new ArgumentException(nameof(workdayDto), $"The object is not existing in the database!");
            }

            entity.ChangeHours(workdayDto.Hours);
            var result = await _workdayRepository.UpdateAsync(entity);
            return result;
        }
        public async Task<Workday> DeleteAsync(DeleteWorkdayDto workdayDto)
        {
            var entity = await _workdayRepository.AsTracking().FirstOrDefaultAsync(e => e.Id == workdayDto.Id);

            if (entity == null)
            {
                throw new ArgumentException(nameof(workdayDto), $"The object is not existing in the database!");
            }

            entity.ChangeHours(0);
            var result = await _workdayRepository.UpdateAsync(entity);
            return result;
        }
    }
}
