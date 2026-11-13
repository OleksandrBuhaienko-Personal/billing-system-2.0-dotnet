using BillingSystem2_0.Domain.Filters.Base;
using System;

namespace BillingSystem2_0.Domain.Filters.Workdays
{
    public class WorkdayFilter : BaseFilter
    {
        public double? Hours { get; set; }
        public Guid? EmployeeId { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public bool IncludeUtmostDates { get; set; } = false;
        public bool ContainsZeroHoursWorkdays { get; set; } = false;
    }
}
