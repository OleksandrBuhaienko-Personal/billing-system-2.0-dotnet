using BillingSystem2_0.WebApi.Models.Workdays;
using FluentValidation;

namespace BillingSystem2_0.WebApi.Models.Validators.Workdays
{
    public class DeleteWorkdayByIdRequestVaidator : AbstractValidator<DeleteWorkdayByIdRequest>
    {
        public DeleteWorkdayByIdRequestVaidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Workday Id is required.");
        }
    }
}
