using BillingSystem2_0.WebApi.Models.Invoices;
using FluentValidation;

namespace BillingSystem2_0.WebApi.Models.Validators.Invoices
{
    public class UpdateInvoiceRequestValidator : AbstractValidator<UpdateInvoiceRequest>
    {
        public UpdateInvoiceRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Invoice Id is required.");

            RuleFor(x => x.DocumentUrl)
                .NotEmpty().WithMessage("DocumentUrl is required.")
                .Length(1, 255).WithMessage("DocumentUrl length should be between 1 and 255 characters.");
        }
    }
}
