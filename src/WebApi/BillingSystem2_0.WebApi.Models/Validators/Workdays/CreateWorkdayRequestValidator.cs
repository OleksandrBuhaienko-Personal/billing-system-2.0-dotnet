using BillingSystem2_0.WebApi.Models.Workdays;
using FluentValidation;

namespace BillingSystem2_0.WebApi.Models.Validators.Workdays
{
    public class CreateWorkdayRequestValidator : AbstractValidator<CreateWorkdayRequest>
    {
        public CreateWorkdayRequestValidator()
        {
            RuleFor(x => x.Hours)
                .GreaterThanOrEqualTo(0).WithMessage("Hours must be greater than or equal to 0.")
                .LessThanOrEqualTo(24).WithMessage("Hours must not exceed 24 in a day.");

            RuleFor(x => x.EmployeeId)
                .NotEmpty().WithMessage("EmployeeId is required.");

            RuleFor(x => x.Date)
                .NotEmpty().WithMessage("Date is required.")
                .LessThanOrEqualTo(DateTime.Now).WithMessage("Date cannot be in the future.");
            // TODO: ensure that this logic is correct
        }
    }
}
