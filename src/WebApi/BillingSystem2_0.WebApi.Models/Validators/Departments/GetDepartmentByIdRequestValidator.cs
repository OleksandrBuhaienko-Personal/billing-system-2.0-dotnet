using BillingSystem2_0.WebApi.Models.Departments;
using FluentValidation;

namespace BillingSystem2_0.WebApi.Models.Validators.Departments
{
    public class GetDepartmentByIdRequestValidator : AbstractValidator<GetDepartmentByIdRequest>
    {
        public GetDepartmentByIdRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required.");
        }
    }
}
