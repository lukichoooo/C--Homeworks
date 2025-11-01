using Core.Entities;
using FluentValidation;

namespace Infrastructure.Validators;

public class AddressValidator : AbstractValidator<Address>
{
    public AddressValidator()
    {
        RuleFor(x => x.City).NotEmpty().WithMessage("ZESTAFONSHI CHAMO BIWOOOOO");
        RuleFor(x => x.Country).NotEmpty().WithMessage("qartveli xar bart?");
        RuleFor(x => x.HomeNumber).NotEmpty().WithMessage("NOMERI daidos brat");
    }
}
