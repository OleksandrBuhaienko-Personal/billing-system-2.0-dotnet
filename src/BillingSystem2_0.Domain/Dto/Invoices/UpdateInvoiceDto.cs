using System;

namespace BillingSystem2_0.Domain.Dto.Invoices
{
    public class UpdateInvoiceDto
    {
        public Guid Id { get; set; }
        public string DocumentUrl { get; set; }
    }
}
