using BillingSystem2_0.WebApi.Models.Users;
using FluentValidation;

namespace BillingSystem2_0.WebApi.Models.Validators.Users
{
    public class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
    {
        public UpdateUserRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("User Id is required.");
            // TODO: Remove PasswordHash validation - due to the encrypted password input to the API from client
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("PasswordHash is required.")
                .MinimumLength(8).WithMessage("PasswordHash must be at least 8 characters long.")
                .Matches(@"[A-Z]").WithMessage("PasswordHash must contain at least one uppercase letter.")
                .Matches(@"[a-z]").WithMessage("PasswordHash must contain at least one lowercase letter.")
                .Matches(@"[0-9]").WithMessage("PasswordHash must contain at least one number.")
                .Matches(@"[\!\@\#\$\%\^\&\*\(\)\_\+\-]").WithMessage("PasswordHash must contain at least one special character.");
        }
    }
}
