using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Interfaces.Services.Base;
using BillingSystem2_0.WebApi.Models.Invoices;
using FastEndpoints;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Invoices
{
    public class GetInvoiceByIdEndpoint : Endpoint<GetInvoiceByIdRequest, InvoiceResponse>
    {
        public IBaseEntityService<Invoice> InvoiceService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Get("api/invoices/id");
            Roles("Acountant", "Admin");
            Description(d => d
            .WithTags("Invoices")
            .WithSummary("Get invoice by id"));
        }

        public override async Task HandleAsync(GetInvoiceByIdRequest request, CancellationToken ct)
        {
            var invoice = await InvoiceService.GetByIdAsync(request.Id);
            var response = Mapper.Map<InvoiceResponse>(invoice);
            await SendAsync(response, cancellation: ct);
        }
    }
}
