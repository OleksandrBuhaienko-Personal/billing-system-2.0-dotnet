using BillingSystem2_0.WebApi.Models.Invoices;
using FluentValidation;

namespace BillingSystem2_0.WebApi.Models.Validators.Invoices
{
    public class CreateInvoiceRequestValidator : AbstractValidator<CreateInvoiceRequest>
    {
        public CreateInvoiceRequestValidator()
        {
            RuleFor(x => x.EmployeeId)
                .NotEmpty().WithMessage("EmployeeId must not be empty.");

            RuleFor(x => x.DateFrom)
                .LessThanOrEqualTo(x => x.DateTo)
                .WithMessage("Start date must be before or equal to the end date.");

            RuleFor(x => x.DateFrom)
                .LessThan(DateTime.Now)
                .WithMessage("Start date must be in the past.");
        }
    }
}
