using Amazon.Lambda.SQSEvents;
using BillingSystem2_0.Domain.Dto.Invoices;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Interfaces.Repository;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.Infrastructure.Aws.InvoiceGenerator.Interfaces;
using BillingSystem2_0.Infrastructure.Aws.Storage.Interfaces;
using Newtonsoft.Json;

namespace BillingSystem2_0.Infrastructure.Aws.InvoiceGenerator.Handlers
{
    internal class SqsMessageHandler : ISqsMessageHandler
    {
        private readonly IInvoiceService _invoiceService;
        private readonly IInvoiceGenerationService _invoiceGenerationService;
        private readonly IBaseRepository<Invoice> _invoiceRepository;
        private readonly IStorageService _storageService;

        public SqsMessageHandler(
            IInvoiceService invoiceService,
            IInvoiceGenerationService invoiceGenerationService,
            IBaseRepository<Invoice> invoiceRepository,
            IStorageService storageService)
        {
            _invoiceService = invoiceService;
            _invoiceGenerationService = invoiceGenerationService;
            _invoiceRepository = invoiceRepository;
            _storageService = storageService;
        }

        public async Task<bool> HandleAsync(SQSEvent.SQSMessage message)
        {
            var dto = JsonConvert.DeserializeObject<GenerateInvoiceDto>(message.Body);

            var createdInvoice = await _invoiceService.GetByIdAsync(dto.InvoiceId);

            if (createdInvoice == null)
            {
                return false;
            }

            var bytes = _invoiceGenerationService.GenerateInvoicePdf(dto);
            var fileName = $"{dto.InvoiceId}_{dto.CreatedDate:yyyyMMddHHmmss}.pdf";
            var documentUrl = await _storageService.UploadInvoiceAsync(bytes, fileName);
            createdInvoice.ChangeDocumentUrl(documentUrl);
            await _invoiceService.UpdateAsync(createdInvoice);
            return true;
        }
    }
}
