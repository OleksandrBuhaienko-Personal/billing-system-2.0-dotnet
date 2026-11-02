using BillingSystem2_0.WebApi.Models.Departments;
using FluentValidation;

namespace BillingSystem2_0.WebApi.Models.Validators.Departments
{
    public class DeleteDepartmentByIdRequestValidator : AbstractValidator<DeleteDepartmentByIdRequest>
    {
        public DeleteDepartmentByIdRequestValidator()
        {
            RuleFor(x => x.Id)
               .NotEmpty().WithMessage("Id is required.");
        }
    }
}
