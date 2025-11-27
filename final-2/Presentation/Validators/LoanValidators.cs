using Core.Dtos;
using FluentValidation;

namespace Presentation.Validators
{
    public class LoanDtoValidator : AbstractValidator<LoanDto>
    {
        public LoanDtoValidator()
        {
            RuleFor(x => x.LoanTime)
                .GreaterThanOrEqualTo(DateTime.UtcNow);
            RuleFor(x => x.Period)
                .LessThanOrEqualTo(TimeSpan.FromDays(30_000));
        }
    }
}
