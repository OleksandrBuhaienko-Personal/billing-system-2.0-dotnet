using System;

namespace BillingSystem2_0.Domain.Dto.Invoices
{
    public class GenerateInvoiceDto
    {
        public Guid InvoiceId { get; set; }
        public string EmployeeFullName { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public string DepartmentName { get; set; }
        public string ProjectName { get; set; }
        public double EmployeeWorkdaysHours { get; set; }
        public decimal Total {  get; set; }
    }
}
