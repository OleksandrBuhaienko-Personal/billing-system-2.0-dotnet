using BillingSystem2_0.Application.QueryBuilders.Base;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Filters.Base;
using LinqKit;

namespace BillingSystem2_0.Application.QueryBuilders
{
    public class ProjectQueryBuilder : BaseQueryBuilder<Project, BaseFilter>
    {
        public ProjectQueryBuilder(IQueryable<Project> projects, BaseFilter filter) : base(projects, filter)
        {
            if (!string.IsNullOrWhiteSpace(Filter.Search))
            {
                FilterExpressions.Add(e => (e.Name).ToLower().Contains(Filter.Search.ToLower()));
            }
        }
        public override IQueryable<Project> ApplyFilters()
        {
            if (FilterExpressions.Any())
            {
                var predicate = PredicateBuilder.New<Project>(true);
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
