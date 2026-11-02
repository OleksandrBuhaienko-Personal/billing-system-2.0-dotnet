using BillingSystem2_0.WebApi.Models.Employees;
using FluentValidation;

namespace BillingSystem2_0.WebApi.Models.Validators.Employees
{
    public class DeleteEmployeeByIdRequestValidator : AbstractValidator<DeleteEmployeeByIdRequest>
    {
        public DeleteEmployeeByIdRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required.");
        }
    }
}
