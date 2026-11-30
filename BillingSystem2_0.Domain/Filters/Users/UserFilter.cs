#nullable enable
using BillingSystem2_0.Domain.Filters.Base;

namespace BillingSystem2_0.Domain.Filters.Users
{
    public class UserFilter : BaseFilter
    {
        public string? Email { get; set; }
    }
}
