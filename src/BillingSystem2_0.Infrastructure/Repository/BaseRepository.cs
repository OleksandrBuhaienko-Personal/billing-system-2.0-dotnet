using BillingSystem2_0.Domain.Entities.BaseEntities;
using BillingSystem2_0.Domain.Interfaces.Repository;
using BillingSystem2_0.Infrastructure.Persistance.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;


namespace BillingSystem2_0.Infrastructure.Persistance.Repository
{
    public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly AppDbContext _appDbContext;

        public BaseRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(IEnumerable<Expression<Func<TEntity, bool>>>? filterExpressions = null)
        {
            // TODO: Зробити повернення всіх entity з пагінацією і передавати в параметри фільтр
            IQueryable<TEntity> query = AsTracking();
            if (filterExpressions != null)
            {
                foreach (var filterExpression in filterExpressions)
                {
                    query = query.Where(filterExpression);
                }
            }
            return await query
                 .Where(e => !e.DeletedAt.HasValue)
                 .ToListAsync();
        }

        public async Task<TEntity> GetByIdAsync(Guid id)
        {
            ArgumentException.ThrowIfNullOrEmpty(nameof(id), "The argument is empty!");
            var entity = await _appDbContext.Set<TEntity>().FindAsync(id);
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(id), $"The entity with Id: {id} is not found!");
            }
            if (entity.IsDeleted)
            {
                throw new ArgumentException("The requested entity doesn't exists!");
            }
            return entity;
        }

        public async Task<TEntity> AddAsync(TEntity entity, bool? isCheckUniqueness = true)
        {
            if (entity == null)
            {
                throw new ArgumentNullException("The argument is null here!");
            }
            if (isCheckUniqueness.HasValue && isCheckUniqueness.Value && (!await IsUnique(entity)))
            {
                throw new ArgumentException(nameof(entity), "This entity is already exists!");
            }
            await _appDbContext.Set<TEntity>().AddAsync(entity);
            await _appDbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<TEntity> RemoveAsync(TEntity entity)
        {
            if (await IsUnique(entity))
            {
                throw new ArgumentException("The entity you requested to delete is not existing in the database!");
            }
            TEntity? response = await _appDbContext.Set<TEntity>().FindAsync(entity.Id);
            if (response == null || response.IsDeleted)
            {
                throw new ArgumentException(entity.ToString(), "The entity you requested to delete," +
                    " does not existing in the database!");
            }
            response.MarkAsDeleted();
            _appDbContext.Set<TEntity>().Update(response);
            await _appDbContext.SaveChangesAsync();
            return response;
        }

        public async Task<TEntity> UpdateAsync(TEntity entity)
        {
            if (await IsUnique(entity))
            {
                throw new ArgumentException("The entity you requested to update is not existing in the database!");
            }
            TEntity? response = await _appDbContext.Set<TEntity>().FindAsync(entity.Id);
            if (response == null || response.IsDeleted)
            {
                throw new ArgumentException(entity.ToString(), "The entity you requested to update," +
                    " does not existing in the database!");
            }
            _appDbContext.Set<TEntity>().Update(entity);
            await _appDbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> IsUnique(TEntity entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException("The argument is null here!");
            }
            TEntity? response = await _appDbContext.Set<TEntity>().FindAsync(entity.Id);
            if (response == null || response.IsDeleted == true)
            {
                return true;
            }
            return false;
        }

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null)
        {
            if (predicate == null)
            {
                return await _appDbContext.Set<TEntity>().CountAsync();
            }
            else
            {
                return await _appDbContext.Set<TEntity>().CountAsync(predicate);
            }
        }
        public IQueryable<TEntity> AsTracking()
        {
            return _appDbContext.Set<TEntity>().AsTracking().Where(e => !e.DeletedAt.HasValue);
        }
        public IQueryable<TEntity> AsNoTracking()
        {
            return _appDbContext.Set<TEntity>().AsNoTracking().Where(e => !e.DeletedAt.HasValue);
        }
    }
}
