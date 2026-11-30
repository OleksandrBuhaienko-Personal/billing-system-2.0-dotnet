using System.Linq.Expressions;
using System.Reflection;
using BillingSystem2_0.Domain.Entities.BaseEntities;
using BillingSystem2_0.Domain.Filters.Base;

namespace BillingSystem2_0.Application.QueryBuilders.Base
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

        /// <summary>
        /// Sorts by <see cref="BaseFilter.SortColumn"/> (ascending unless SortAscending is false).
        /// Without a valid sort column the results are ordered by CreatedAt so paging stays stable.
        /// </summary>
        public virtual IQueryable<TEntity> ApplySort()
        {
            var ascending = Filter.SortAscending ?? false;

            PropertyInfo? propertyInfo = null;
            if (!string.IsNullOrWhiteSpace(Filter.SortColumn))
            {
                propertyInfo = typeof(TEntity).GetProperty(Filter.SortColumn.Trim(),
                    BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
            }

            if (propertyInfo == null)
            {
                return ascending
                    ? Query.OrderBy(e => e.CreatedAt).ThenBy(e => e.Id)
                    : Query.OrderByDescending(e => e.CreatedAt).ThenByDescending(e => e.Id);
            }

            var parameter = Expression.Parameter(typeof(TEntity), "x");
            var property = Expression.Property(parameter, propertyInfo);
            var lambda = Expression.Lambda(property, parameter);

            var methodName = ascending ? "OrderBy" : "OrderByDescending";
            var method = typeof(Queryable).GetMethods()
                .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                .MakeGenericMethod(typeof(TEntity), property.Type);
            return (IQueryable<TEntity>)method.Invoke(null, new object[] { Query, lambda })!;
        }

        public IQueryable<TEntity> ApplyPagination()
        {
            var offset = Filter.Offset ?? BaseFilter.DefaultOffset;
            var pageSize = Filter.PageSize ?? BaseFilter.DefaultPageSize;
            Query = Query.Skip(offset).Take(pageSize);
            return Query;
        }
    }
}
