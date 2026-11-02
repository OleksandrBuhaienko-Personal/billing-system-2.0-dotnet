using BillingSystem2_0.WebApi.Models.Departments;
using FluentValidation;

namespace BillingSystem2_0.WebApi.Models.Validators.Departments
{
    public  class CreateDepartmentRequestValidator : AbstractValidator<CreateDepartmentRequest>
    {
        public CreateDepartmentRequestValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .Length(2, 50).WithMessage("Name must be between 2 and 50 characters.");
        }
    }
}
