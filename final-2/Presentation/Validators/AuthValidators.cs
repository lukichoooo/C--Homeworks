using System.Data;
using Core.Dtos;
using FluentValidation;
using Microsoft.Extensions.Options;

namespace Presentation.Validators
{
    public class LoginValidator : AbstractValidator<LoginRequest>
    {
        public LoginValidator(IOptions<AuthValidatorSettings> options)
        {
            AuthValidatorSettings settings = options.Value;

            RuleFor(x => x.Email)
                .EmailAddress()
                .NotEmpty();
            RuleFor(x => x.Password)
                .MinimumLength(settings.MinPasswordLength)
                .MaximumLength(settings.MaxPasswordLength);
            RuleFor(x => x.UserName)
                .MinimumLength(settings.MinUsernameLength)
                .MaximumLength(settings.MaxUsernameLength);
        }
    }

    public class RegisterValidator : AbstractValidator<RegisterRequest>
    {
        public RegisterValidator(IOptions<AuthValidatorSettings> options)
        {
            AuthValidatorSettings settings = options.Value;

            RuleFor(x => x.Email)
                .EmailAddress()
                .NotEmpty();
            RuleFor(x => x.Password)
                .MinimumLength(settings.MinPasswordLength)
                .MaximumLength(settings.MaxPasswordLength);
            RuleFor(x => x.UserName)
                .MinimumLength(settings.MinUsernameLength)
                .MaximumLength(settings.MaxUsernameLength);
        }
    }
}
