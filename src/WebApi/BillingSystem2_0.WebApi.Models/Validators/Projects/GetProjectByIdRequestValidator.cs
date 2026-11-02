using BillingSystem2_0.WebApi.Models.Projects;
using FluentValidation;

namespace BillingSystem2_0.WebApi.Models.Validators.Projects
{
    public class GetProjectByIdRequestValidator : AbstractValidator<GetProjectByIdRequest>
    {
        public GetProjectByIdRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Id is required.");
        }
    }
}
