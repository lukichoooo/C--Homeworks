using Core.Dtos;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace Presentation.Validators
{
    public class UserDetailsValidator : AbstractValidator<UserDetails>
    {
        public UserDetailsValidator(IOptions<AuthValidatorSettings> options)
        {
            AuthValidatorSettings settings = options.Value;
            RuleFor(x => x.UserName)
                .MinimumLength(settings.MinUsernameLength)
                .MaximumLength(settings.MaxUsernameLength);
            RuleFor(x => x.Email)
                .EmailAddress();
            RuleFor(x => x.FirstName)
                .MinimumLength(4)
                .MaximumLength(20);
            RuleFor(x => x.LastName)
                .MinimumLength(4)
                .MaximumLength(20);
        }
    }
}
