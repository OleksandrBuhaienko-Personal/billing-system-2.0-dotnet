using BillingSystem2_0.Application.QueryBuilders.Base;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Filters.Employees;
using LinqKit;

namespace BillingSystem2_0.Domain.QueryBuilders
{
    public class EmployeeQueryBuilder : BaseQueryBuilder<Employee, EmployeeFilter>
    {
        public EmployeeQueryBuilder(IQueryable<Employee> employees, EmployeeFilter filter) : base(employees, filter)
        {
            if (Filter.DepartmentId.HasValue)
            {
                FilterExpressions.Add(e => e.DepartmentId == Filter.DepartmentId.Value);
            }
            if (Filter.ProjectId.HasValue)
            {
                FilterExpressions.Add(e => e.ProjectId == Filter.ProjectId.Value);
            }
            if (!string.IsNullOrWhiteSpace(Filter.Search))
            {
                FilterExpressions.Add(e => (e.FirstName + " " + e.LastName).ToLower().Contains(Filter.Search.ToLower()));
            }
        }
        public override IQueryable<Employee> ApplyFilters()
        {
            if (FilterExpressions.Any())
            {
                var predicate = PredicateBuilder.New<Employee>(true);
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
