namespace BillingSystem2_0.WebApi.Models.Invoices
{
    public record GetInvoiceByIdRequest
    {
        public Guid Id { get; set; }
    }
}
