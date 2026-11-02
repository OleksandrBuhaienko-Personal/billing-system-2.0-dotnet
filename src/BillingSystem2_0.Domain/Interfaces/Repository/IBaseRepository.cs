using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace BillingSystem2_0.Domain.Interfaces.Repository
{
    public interface IBaseRepository<TEntity> where TEntity : class
    {
        Task<TEntity> AddAsync(TEntity entity, bool? isCheckUniqueness = true);
        Task<TEntity> GetByIdAsync(Guid id);
        Task<IEnumerable<TEntity>> GetAllAsync(IEnumerable<Expression<Func<TEntity, bool>>> filterExpressions = null);
        Task<TEntity> UpdateAsync(TEntity objModel);
        Task<TEntity> RemoveAsync(TEntity objModel);
        Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate = null);
        Task<bool> IsUnique(TEntity entity);
        IQueryable<TEntity> AsTracking();
        IQueryable<TEntity> AsNoTracking();

        //void Dispose();
    }
}
