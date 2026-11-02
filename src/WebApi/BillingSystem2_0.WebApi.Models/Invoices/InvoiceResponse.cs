using BillingSystem2_0.WebApi.Models.Employees;

namespace BillingSystem2_0.WebApi.Models.Invoices
{
    public record InvoiceResponse
    {
        public Guid Id { get; set; }
        public Guid EmployeeId { get; set; }
        public EmployeeResponse Employee { get; set; }
        public string? DocumentUrl { get; set; }
        public int MonthOfCreating { get; set; }
        public int YearOfCreating { get; set; }
    }
}
