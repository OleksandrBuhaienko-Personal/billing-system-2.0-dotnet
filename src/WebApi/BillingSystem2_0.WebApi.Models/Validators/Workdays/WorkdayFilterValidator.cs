using BillingSystem2_0.Domain.Filters.Workdays;
using BillingSystem2_0.WebApi.Models.Validators.Common;
using FluentValidation;

namespace BillingSystem2_0.WebApi.Models.Validators.Workdays
{
    public class WorkdayFilterValidator : AbstractValidator<WorkdayFilter>
    {
        public WorkdayFilterValidator()
        {
            Include(new BaseFilterValidator());
            RuleFor(x => x.Hours)
               .GreaterThanOrEqualTo(0).WithMessage("Hours must be greater than or equal to 0.")
               .LessThanOrEqualTo(24).WithMessage("Hours must be less than or equal to 24");
        }
    }
}
