using BillingSystem2_0.Domain.Filters.Invoices;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.WebApi.Models.Invoices;
using FastEndpoints;
using Microsoft.AspNetCore.Mvc;
using IMapper = AutoMapper.IMapper;

namespace BillingSystem2_0.WebAPI.Endpoints.Invoices
{
    public class GetAllInvoicesByEmployeeIdEndpoint : Endpoint<InvoiceFilter, InvoiceResponse[]>
    {
        public IInvoiceService InvoiceService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Get("api/employees/EmployeeId/invoices");
            Roles("Acountant", "Admin");
            Description(d => d
            .WithTags("Invoices")
            .WithSummary("Get all invoices by employee Id!"));
        }

        public override async Task HandleAsync([Microsoft.AspNetCore.Mvc.FromQuery] InvoiceFilter filter, CancellationToken ct)
        {
            var filteredInvoices = await InvoiceService.GetAllFilteredAsync(filter);
            InvoiceResponse[] filteredResponse = Mapper.Map<IEnumerable<InvoiceResponse>>(filteredInvoices).ToArray();
            await SendAsync(filteredResponse, cancellation: ct);
        }
    }
}
