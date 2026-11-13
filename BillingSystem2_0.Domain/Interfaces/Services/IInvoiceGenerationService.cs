using System.Threading.Tasks;
using BillingSystem2_0.Domain.Dto.Invoices;

namespace BillingSystem2_0.Domain.Interfaces.Services
{
    public interface IInvoiceGenerationService
    {
        byte[] GenerateInvoicePdf(GenerateInvoiceDto invoiceDto);
    }
}
