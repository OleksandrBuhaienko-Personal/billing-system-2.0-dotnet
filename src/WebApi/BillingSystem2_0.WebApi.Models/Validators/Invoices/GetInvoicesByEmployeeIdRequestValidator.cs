using BillingSystem2_0.WebApi.Models.Invoices;
using FluentValidation;

namespace BillingSystem2_0.WebApi.Models.Validators.Invoices
{
    public class GetInvoicesByEmployeeIdRequestValidator : AbstractValidator<GetInvoicesByEmployeeIdRequest>
    {
        public GetInvoicesByEmployeeIdRequestValidator()
        {
            RuleFor(e => e.EmployeeId)
                .NotEmpty().WithMessage("EmployeeId is required.");
        }
    }
}
