using System;

namespace BillingSystem2_0.Domain.Dto.Invoices
{
    public class CreateInvoiceDto
    {
        public Guid EmployeeId { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
    }
}
