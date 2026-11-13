using AutoMapper;
using BillingSystem2_0.Domain.Dto.Invoices;
using BillingSystem2_0.Domain.Entities.Domain;
using BillingSystem2_0.WebApi.Models.Invoices;

namespace BillingSystem2_0.WebAPI.MappingProfiles
{
    public class InvoiceMappingProfile : Profile
    {
        public InvoiceMappingProfile()
        {
            CreateMap<Invoice, InvoiceResponse>()
                .ForMember(dest => dest.DocumentUrl, opt => opt.MapFrom(src => src.DocumentUrl ?? ""));
            CreateMap<CreateInvoiceRequest, CreateInvoiceDto>()
                .ForMember(dest => dest.DateFrom, opt => opt.MapFrom(src => src.DateFrom))
                .ForMember(dest => dest.DateTo, opt => opt.MapFrom(src => src.DateTo));
            CreateMap<CreateInvoiceRequest, CreateInvoiceDto>();
                
            CreateMap<UpdateInvoiceRequest, UpdateInvoiceDto>()
                .ForMember(dest => dest.DocumentUrl, opt => opt.MapFrom(src => src.DocumentUrl ?? ""));
        }
    }
}
