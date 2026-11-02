using BillingSystem2_0.Domain.Filters.Base;
using System;

namespace BillingSystem2_0.Domain.Filters.Invoices
{
    public class InvoiceFilter : BaseFilter
    {
        public Guid? EmployeeId { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public bool IncludeUtmostDates { get; set; } = false;
    }
}
