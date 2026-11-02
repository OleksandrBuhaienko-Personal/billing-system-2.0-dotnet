using BillingSystem2_0.Domain.Filters.Employees;
using BillingSystem2_0.WebApi.Models.Validators.Common;
using FluentValidation;

namespace BillingSystem2_0.WebApi.Models.Validators.Employees
{
    public class EmployeeFilterValidator :AbstractValidator<EmployeeFilter>
    {
        public EmployeeFilterValidator()
        {
            Include(new BaseFilterValidator());
            RuleFor(x => x.Salary)
                .GreaterThanOrEqualTo(0).WithMessage("Salary must be greater than or equal to 0.");
        }
    }
}
