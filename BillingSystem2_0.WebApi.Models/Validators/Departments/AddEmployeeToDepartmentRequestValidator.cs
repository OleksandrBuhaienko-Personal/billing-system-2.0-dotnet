using BillingSystem2_0.WebApi.Models.Departments;
using FluentValidation;

namespace BillingSystem2_0.WebApi.Models.Validators.Departments
{
    public class AddEmployeeToDepartmentRequestValidator : AbstractValidator<AddEmployeeToDepartmentRequest>
    {
        public AddEmployeeToDepartmentRequestValidator()
        {
            RuleFor(x => x.EmployeeId)
               .NotEmpty().WithMessage("Id is required.");
            RuleFor(x => x.DepartmentId)
               .NotEmpty().WithMessage("Id is required.");
        }
    }
}
