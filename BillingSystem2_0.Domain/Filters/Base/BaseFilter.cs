#nullable enable
namespace BillingSystem2_0.Domain.Filters.Base
{
    /// <summary>
    /// Paging, search and sort options shared by all list endpoints.
    /// Every property is optional: nullable properties are shown as optional query
    /// parameters in Swagger, and missing values fall back to the defaults below.
    /// </summary>
    public class BaseFilter
    {
        public const int DefaultOffset = 0;
        public const int DefaultPageSize = 10;

        /// <summary>Optional text search. Ignored when empty.</summary>
        public string? Search { get; set; }

        /// <summary>Optional property name to sort by (case-insensitive).</summary>
        public string? SortColumn { get; set; }

        /// <summary>Sort direction for <see cref="SortColumn"/>. Ascending when not set.</summary>
        public bool? SortAscending { get; set; }

        /// <summary>Number of items to skip. Defaults to <see cref="DefaultOffset"/>.</summary>
        public int? Offset { get; set; }

        /// <summary>Number of items to return (1-50). Defaults to <see cref="DefaultPageSize"/>.</summary>
        public int? PageSize { get; set; }
    }
}
