using BillingSystem2_0.WebApi.Models.Users;
using FluentValidation;

namespace BillingSystem2_0.WebApi.Models.Validators.Users
{
    public class GetUserByIdRequestValidator : AbstractValidator<GetUserByIdRequest>
    {
        public GetUserByIdRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("User Id is required.");
        }
    }
}
