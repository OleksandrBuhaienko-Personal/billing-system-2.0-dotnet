using BillingSystem2_0.Application.Services;
using BillingSystem2_0.Domain.Filters.Invoices;
using BillingSystem2_0.Domain.Filters.Workdays;
using BillingSystem2_0.Domain.Interfaces.Services;
using BillingSystem2_0.WebApi.Models.Shared;
using FastEndpoints;
using Microsoft.AspNetCore.Mvc;
using IMapper = AutoMapper.IMapper;


namespace BillingSystem2_0.WebAPI.Endpoints.Invoices
{
    public class GetAllFilteredInvoicesCountEndpoint : Endpoint<InvoiceFilter, ItemsCountResponse>
    {
        public IInvoiceService InvoiceService { get; set; } = null!;
        public IMapper Mapper { get; set; } = null!;

        public override void Configure()
        {
            Get("/api/invoices/count");
            AllowAnonymous();
            Description(d => d
            .WithTags("Workdays")
            .WithSummary("Get all filtered invoices count!"));
        }

        public override async Task HandleAsync([Microsoft.AspNetCore.Mvc.FromQuery] InvoiceFilter filter, CancellationToken ct)
        {
            var countDto = await InvoiceService.GetAllFilteredCountAsync(filter);
            var response = Mapper.Map<ItemsCountResponse>(countDto);
            await SendAsync(response, cancellation: ct);
        }
    }
}
