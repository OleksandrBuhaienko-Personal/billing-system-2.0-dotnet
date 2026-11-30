using BillingSystem2_0.Application.QueryBuilders.Base;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Filters.Invoices;
using LinqKit;

namespace BillingSystem2_0.Application.QueryBuilders
{
    public class InvoiceQueryBuilder : BaseQueryBuilder<Invoice, InvoiceFilter>
    {
        public InvoiceQueryBuilder(IQueryable<Invoice> invoices, InvoiceFilter filter) : base(invoices, filter)
        {
            Filter.DateFrom = Filter.DateFrom?.ToUniversalTime();
            Filter.DateTo = Filter.DateTo?.ToUniversalTime();

            if(!string.IsNullOrWhiteSpace(Filter.Search))
            {
                FilterExpressions.Add(i => (i.Employee.FirstName + i.Employee.LastName).ToLower().Contains(Filter.Search.ToLower()));//TODO: Fix search, doesn't work
            }
            if (Filter.EmployeeId.HasValue)
            {
               FilterExpressions.Add(e => e.EmployeeId == Filter.EmployeeId.Value);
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
        }

        public override IQueryable<Invoice> ApplyFilters()
        {
            if (FilterExpressions.Any())
            {
                var predicate = PredicateBuilder.New<Invoice>(true);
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
