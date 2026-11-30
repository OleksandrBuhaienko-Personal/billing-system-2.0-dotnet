using BillingSystem2_0.Application.QueryBuilders.Base;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Filters.Users;
using LinqKit;

namespace BillingSystem2_0.Application.QueryBuilders
{
    public class UserQueryBuilder : BaseQueryBuilder<User, UserFilter>
    {
        public UserQueryBuilder(IQueryable<User> users, UserFilter filter) : base(users, filter)
        {
            if (!string.IsNullOrWhiteSpace(Filter.Email))
            {
                FilterExpressions.Add(e => (e.Email).ToLower().Contains(Filter.Email.ToLower()));
            }
        }

        public override IQueryable<User> ApplyFilters()
        {
            if (FilterExpressions.Any())
            {
                var predicate = PredicateBuilder.New<User>(true);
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
