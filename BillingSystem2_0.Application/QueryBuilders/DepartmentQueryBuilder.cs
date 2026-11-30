using BillingSystem2_0.Application.QueryBuilders.Base;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Filters.Base;
using LinqKit;

namespace BillingSystem2_0.Application.QueryBuilders
{
    public class DepartmentQueryBuilder : BaseQueryBuilder<Department, BaseFilter>
    {
        public DepartmentQueryBuilder(IQueryable<Department> departments, BaseFilter filter) : base(departments, filter)
        {
            if (!string.IsNullOrWhiteSpace(Filter.Search))
            {
                FilterExpressions.Add(d => (d.Name).ToLower().Contains(Filter.Search.ToLower()));
            }
        }
        public override IQueryable<Department> ApplyFilters()
        {
            if (FilterExpressions.Any())
            {
                var predicate = PredicateBuilder.New<Department>(true);
                foreach (var expression in FilterExpressions)
                {
                    predicate = predicate.And(expression);
                }

                Query = Query.Where(predicate);
            }
            return Query;
        }
    }
}
