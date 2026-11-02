using BillingSystem2_0.WebApi.Models.Invoices;
using FluentValidation;

namespace BillingSystem2_0.WebApi.Models.Validators.Invoices
{
    public class DownloadInvoiceRequestValidator : AbstractValidator<DownloadInvoiceRequest>
    {
        public DownloadInvoiceRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required for invoice downloading!");
        }
    }
}
