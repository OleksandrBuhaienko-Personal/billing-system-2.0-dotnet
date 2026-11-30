using BillingSystem2_0.WebApi.Models.Workdays;
using FluentValidation;

namespace BillingSystem2_0.WebApi.Models.Validators.Workdays
{
    public class GetWorkdayByIdRequestValidator : AbstractValidator<GetWorkdayByIdRequest>
    {
        public GetWorkdayByIdRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Workday Id is required.");
        }
    }
}
