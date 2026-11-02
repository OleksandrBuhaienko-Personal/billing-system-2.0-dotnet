using BillingSystem2_0.WebApi.Models.Projects;
using FluentValidation;

namespace BillingSystem2_0.WebApi.Models.Validators.Projects
{
    public class AddEmployeeToProjectRequestValidator : AbstractValidator<AddEmployeeToProjectRequest>
    {
        public AddEmployeeToProjectRequestValidator()
        {
            RuleFor(x => x.EmployeeId)
              .NotEmpty().WithMessage("Id is required.");
            RuleFor(x => x.ProjectId)
               .NotEmpty().WithMessage("Id is required.");
        }
    }
}
