using BillingSystem2_0.Domain.Dto.Invoices;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.WebApi.Models.Invoices;
using FastEndpoints;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Invoices
{
    public class CreateInvoiceEndpoint : Endpoint<CreateInvoiceRequest, InvoiceResponse>
    {
        public IInvoiceService InvoiceService{ get; set; } = null!;
        public IInvoiceGenerationService InvoiceGenerationService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Post("api/invoices");
            Roles("Acountant", "Admin");
            Description(d => d
            .WithTags("Invoices")
            .WithSummary("Create an invoice"));
        }

        public override async Task HandleAsync(CreateInvoiceRequest request, CancellationToken ct)
        {
            var invoiceDto = Mapper.Map<CreateInvoiceDto>(request);
            var createdInvoice = await InvoiceService.CreateAsync(invoiceDto);
            //Invoke lambda function through the SQS message 
            //Endpoint -created invoice-> SQS -> lambda -> InvoiceGeneration -> S3 -> Lambda update invoice url
            var response = Mapper.Map<InvoiceResponse>(createdInvoice);
            await SendAsync(response, cancellation: ct);
        }
    }
}
