using BillingSystem2_0.Application.QueryBuilders.Base;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Filters.Workdays;
using LinqKit;

namespace BillingSystem2_0.Application.QueryBuilders
{
    public class WorkdayQueryBuilder : BaseQueryBuilder<Workday, WorkdayFilter>
    {
        public WorkdayQueryBuilder(IQueryable<Workday> workdays, WorkdayFilter filter) : base(workdays, filter)
        {
            Filter.DateFrom = Filter.DateFrom?.ToUniversalTime();
            Filter.DateTo = Filter.DateTo?.ToUniversalTime();

            if (Filter.ContainsZeroHoursWorkdays == true)
            {
                FilterExpressions.Add(e => e.Hours >= 0);
            }
            else
            {
                FilterExpressions.Add(e => e.Hours > 0);
            }

            if (Filter.Hours.HasValue)
            {
                FilterExpressions.Add(e => e.Hours == Filter.Hours);
            }

            if (Filter.DateFrom.HasValue)
            {
                if (Filter.IncludeUtmostDates == true)
                {
                    FilterExpressions.Add(e => e.CreatedAt >= Filter.DateFrom.Value);
                }
                else
                {
                    FilterExpressions.Add(e => e.CreatedAt > Filter.DateFrom.Value);
                }
            }

            if (Filter.DateTo.HasValue)
            {
                if (Filter.IncludeUtmostDates == true)
                {
                    FilterExpressions.Add(e => e.CreatedAt <= Filter.DateTo.Value);
                }
                else
                {
                    FilterExpressions.Add(e => e.CreatedAt < Filter.DateTo.Value);
                }
            }

            if (Filter.EmployeeId.HasValue)
            {
                FilterExpressions.Add(e => e.EmployeeId == Filter.EmployeeId);
            }
        }

        public override IQueryable<Workday> ApplyFilters()
        {
            if (FilterExpressions.Any())
            {
                var predicate = PredicateBuilder.New<Workday>(true);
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