namespace BillingSystem2_0.WebApi.Models.Invoices
{
    public record UpdateInvoiceRequest
    {
        public Guid Id { get; set; }
        public string? DocumentUrl { get; set; }
    }
}
