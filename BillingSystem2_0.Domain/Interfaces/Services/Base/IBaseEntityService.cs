using BillingSystem2_0.Domain.Entities.BaseEntities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BillingSystem2_0.Domain.Interfaces.Services.Base
{
    public interface IBaseEntityService<TEntity> where TEntity : BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllAsync();
        Task<TEntity> GetByIdAsync(Guid id);
        Task<TEntity> CreateAsync(TEntity entity);
        Task<TEntity> UpdateAsync(TEntity entity);
        Task<TEntity> DeleteAsync(Guid id);
    }
}
