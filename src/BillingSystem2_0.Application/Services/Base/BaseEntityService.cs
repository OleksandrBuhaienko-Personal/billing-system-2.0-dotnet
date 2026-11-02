using BillingSystem2_0.Domain.Entities.BaseEntities;
using BillingSystem2_0.Domain.Interfaces.Repository;
using BillingSystem2_0.Domain.Interfaces.Services.Base;

namespace BillingSystem2_0.Application.Services.Base
{
    public class BaseEntityService<TEntity> : IBaseEntityService<TEntity> where TEntity : BaseEntity
    {
        protected readonly IBaseRepository<TEntity> _repository;

        public BaseEntityService(IBaseRepository<TEntity> repository)
        {
            _repository = repository;
        }

        public virtual async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }
        public virtual async Task<TEntity> GetByIdAsync(Guid id)
        {
            ArgumentException.ThrowIfNullOrEmpty(nameof(id));
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
            {
                throw new NullReferenceException($"{typeof(TEntity).Name} does not exist!");
            }
            return entity;
        }
        public virtual async Task<TEntity> CreateAsync(TEntity entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            return await _repository.AddAsync(entity);
        }
        public virtual async Task<TEntity> UpdateAsync(TEntity entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            return await _repository.UpdateAsync(entity);
        }
        public virtual async Task<TEntity> DeleteAsync(Guid id)
        {
            var entity = await GetByIdAsync(id);
            return await _repository.RemoveAsync(entity);
        }
    }
}
