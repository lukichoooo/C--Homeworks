using Core.Dtos;
using Core.Interfaces;
using FluentValidation;

namespace Presentation.Validators;

public class PersonRegisterValidator : AbstractValidator<PersonRegisterDto>
{
    public PersonRegisterValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MinimumLength(0).MaximumLength(50);
        RuleFor(x => x.LastName).NotEmpty().MinimumLength(0).MaximumLength(50);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(0).MaximumLength(50);
        RuleFor(x => x.JobPosition).NotEmpty().MinimumLength(0).MaximumLength(50);
        RuleFor(x => x.Salary).NotEmpty().InclusiveBetween(0, 10000);
        RuleFor(x => x.WorkExperience).NotEmpty();
        RuleFor(x => x.PersonAddress).SetValidator(new AddressValidator());
    }
}

public class PersonLoginValidator : AbstractValidator<PersonLoginDto>
{
    public PersonLoginValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(0).MaximumLength(50);
    }
}


public class PersonDtoValidator : AbstractValidator<PersonDto>
{
    public PersonDtoValidator(IPersonService personService)
    {
        RuleFor(x => x.Id)
            .MustAsync(async (id, token) => await personService.Exists(id))
            .WithMessage("Person does not exist.");

        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
    }
}

