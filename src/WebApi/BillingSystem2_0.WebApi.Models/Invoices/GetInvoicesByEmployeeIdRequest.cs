namespace BillingSystem2_0.WebApi.Models.Invoices
{
    public record GetInvoicesByEmployeeIdRequest
    {
        public Guid EmployeeId { get; set; }
    }
}
