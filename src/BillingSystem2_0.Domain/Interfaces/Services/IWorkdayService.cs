using BillingSystem2_0.Domain.Dto.Shared;
using BillingSystem2_0.Domain.Dto.Workdays;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Filters.Workdays;
using BillingSystem2_0.Domain.Interfaces.Services.Base;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BillingSystem2_0.Domain.Interfaces.Services
{
    public interface IWorkdayService : IBaseEntityService<Workday>
    {
        Task<IEnumerable<Workday>> GetAllFilteredAsync(WorkdayFilter filter);
        Task<Workday> CreateAsync(CreateWorkdayDto workdayDto);
        Task<Workday> UpdateAsync(UpdateWorkdayDto workdayDto);
        Task<Workday> DeleteAsync(DeleteWorkdayDto workdayDto);
        Task<ItemsCountDto> GetAllFilteredCountAsync (WorkdayFilter filter);
    }
}
