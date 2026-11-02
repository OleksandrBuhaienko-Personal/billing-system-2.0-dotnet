using BillingSystem2_0.Domain.Entities.BaseEntities;
using BillingSystem2_0.Domain.Filters.Base;
using System.Linq.Expressions;
using System.Reflection;

namespace BillingSystem2_0.Domain.QueryBuilders.Base
{
    public abstract class BaseQueryBuilder<TEntity, TFilter> 
        where TEntity : BaseEntity
        where TFilter: BaseFilter
    {
        public IQueryable<TEntity> Query;
        protected TFilter Filter;
        protected List<Expression<Func<TEntity, bool>>> FilterExpressions;

        public BaseQueryBuilder(IQueryable<TEntity> entities, TFilter filter)
        {
            Query = entities ?? throw new ArgumentNullException(nameof(entities), "The argument is null!");
            Filter = filter ?? throw new ArgumentNullException(nameof(filter), "The argument is null!");
            FilterExpressions = new List<Expression<Func<TEntity, bool>>>();
        }

        public abstract IQueryable<TEntity> ApplyFilters();
        //TODO: Refactor Apply filters method to generic method in Base Query Filter
        public virtual IQueryable<TEntity> Apply()
        {
            Query = ApplyFilters();
            Query = ApplySort();
            Query = ApplyPagination();

            return Query;
        }

        public virtual IQueryable<TEntity> ApplyWithoutPagination()
        {
            Query = ApplyFilters();
            Query = ApplySort();

            return Query;
        }

        public virtual IQueryable<TEntity> ApplySort()
        {
            if (string.IsNullOrEmpty(Filter.SortColumn) || string.IsNullOrWhiteSpace(Filter.SortColumn))
            {
                return Query;
            }

            var entityType = typeof(TEntity);
            var propertyInfo = entityType.GetProperty(Filter.SortColumn,
                BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

            if (propertyInfo == null)
            {
                return Query;
            }

            var parameter = Expression.Parameter(typeof(TEntity), "x");
            var property = Expression.Property(parameter, Filter.SortColumn);
            var lambda = Expression.Lambda(property, parameter);

            if(Filter.SortAscending.HasValue)
            {
                var methodName = Filter.SortAscending.Value ? "OrderBy" : "OrderByDescending";
                var method = typeof(Queryable).GetMethods()
                    .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .MakeGenericMethod(typeof(TEntity), property.Type);
                return (IQueryable<TEntity>)method.Invoke(null, new object[] { Query, lambda });
            }
            return Query;
        }

        public IQueryable<TEntity> ApplyPagination()
        {
            Query = Query.Skip(Filter.Offset).Take(Filter.PageSize);
            return Query;
        }
    }
}
