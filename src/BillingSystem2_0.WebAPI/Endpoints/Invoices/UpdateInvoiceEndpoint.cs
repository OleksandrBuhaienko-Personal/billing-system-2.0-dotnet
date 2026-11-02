using BillingSystem2_0.Domain.Dto.Invoices;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.WebApi.Models.Invoices;
using FastEndpoints;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Invoices
{
    public class UpdateInvoiceEndpoint : Endpoint<UpdateInvoiceRequest, InvoiceResponse>
    {
        public IInvoiceService InvoiceService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Put("api/invoices/");
            Roles("Acountant", "Admin");
            Description(d => d
            .WithTags("Invoices")
            .WithSummary("Update invoice"));
        }

        public override async Task HandleAsync(UpdateInvoiceRequest request, CancellationToken ct)
        {
            var invoiceDto = Mapper.Map<UpdateInvoiceDto>(request);
            var updatedInvoice = await InvoiceService.UpdateAsync(invoiceDto);
            var response = Mapper.Map<InvoiceResponse>(updatedInvoice);
            await SendAsync(response, cancellation: ct);
        }
    }
}
