using BillingSystem2_0.WebApi.Models.Auth;
using FluentValidation;

namespace BillingSystem2_0.WebApi.Models.Validators.Auth
{
    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.Email)
                 .NotEmpty().WithMessage("Email is required.")
                 .EmailAddress().WithMessage("A valid email address is required.");
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("PasswordHash is required.")
                .MinimumLength(8).WithMessage("PasswordHash must be at least 8 characters long.");
        }
    }
}
