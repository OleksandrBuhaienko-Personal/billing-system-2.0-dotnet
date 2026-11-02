using BillingSystem2_0.WebApi.Models.Invoices;
using FluentValidation;

namespace BillingSystem2_0.WebApi.Models.Validators.Invoices
{
    public class GetInvoiceByIdRequestValidator : AbstractValidator<GetInvoiceByIdRequest>
    {
        public GetInvoiceByIdRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Invoice Id is required.");
        }
    }
}
