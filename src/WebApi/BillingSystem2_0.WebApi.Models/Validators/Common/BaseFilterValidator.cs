using BillingSystem2_0.Domain.Filters.Base;
using FluentValidation;

namespace BillingSystem2_0.WebApi.Models.Validators.Common
{
    public class BaseFilterValidator : AbstractValidator<BaseFilter>
    {
        public BaseFilterValidator()
        {
            RuleFor(x => x.Search)
                .MaximumLength(100).WithMessage("Search string can't exceed 100 characters.");

            RuleFor(x => x.Offset)
                .GreaterThanOrEqualTo(0).WithMessage("Offset must be greater than or equal to 0.");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 50).WithMessage("PageSize must be between 1 and 50.");
        }
    }
}
