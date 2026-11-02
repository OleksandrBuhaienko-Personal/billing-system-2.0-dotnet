using BillingSystem2_0.Domain.Dto.Invoices;
using System.Threading.Tasks;

namespace BillingSystem2_0.Domain.Interfaces.Services.Messaging
{
    public interface IMessagingService
    {
        Task SendMessageAsync(GenerateInvoiceDto dto);
    }
}
