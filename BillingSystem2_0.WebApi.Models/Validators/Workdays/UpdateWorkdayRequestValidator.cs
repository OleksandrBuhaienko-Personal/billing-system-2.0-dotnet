using BillingSystem2_0.WebApi.Models.Workdays;
using FluentValidation;

namespace BillingSystem2_0.WebApi.Models.Validators.Workdays
{
    public class UpdateWorkdayRequestValidator : AbstractValidator<UpdateWorkdayRequest>
    {
        public UpdateWorkdayRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Workday Id is required!");
            RuleFor(x => x.Hours)
                .GreaterThanOrEqualTo(0).WithMessage("Hours must be greater than or equal to 0.")
                .LessThanOrEqualTo(24).WithMessage("Hours must not exceed 24 in a day.");
        }
    }
}
