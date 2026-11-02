using BillingSystem2_0.Domain.Dto.Invoices;
using BillingSystem2_0.Domain.Dto.Shared;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.Domain.Filters.Invoices;
using BillingSystem2_0.Domain.Interfaces.Services.Base;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BillingSystem2_0.Domain.Interfaces.Services
{
    public interface IInvoiceService : IBaseEntityService<Invoice>
    {
        Task<Invoice> CreateAsync(CreateInvoiceDto invoiceDto);
        Task<Invoice> UpdateAsync(UpdateInvoiceDto invoiceDto);
        Task<IEnumerable<Invoice>> GetAllFilteredAsync(InvoiceFilter filter);
        Task<ItemsCountDto> GetAllFilteredCountAsync(InvoiceFilter filter);
        Task<GenerateInvoiceDto> GetGenerateInvoiceDto(Invoice invoice, (DateTime DateFrom, DateTime DateTo) dateRange);
    }
}
