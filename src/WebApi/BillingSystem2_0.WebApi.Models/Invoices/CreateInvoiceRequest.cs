namespace BillingSystem2_0.WebApi.Models.Invoices
{
    public record CreateInvoiceRequest
    {
        public Guid EmployeeId { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
    }
}
