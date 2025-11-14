using Core.Dtos;
using Core.Entities;
using Core.Interfaces;

namespace Infrastructure.Services;

public class PersonMapper : IPersonMapper
{

    public Person ToPerson(PersonDto dto)
    {
        return new Person
        {
            Id = dto.Id,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
        };
    }

    public Person ToPerson(PersonRegisterDto dto)
    {
        return new Person
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Password = dto.Password,
            Role = dto.Role,
            JobPosition = dto.JobPosition,
            Salary = dto.Salary,
            WorkExperience = dto.WorkExperience,
            PersonAddress = dto.PersonAddress,
        };
    }

    public Person ToPerson(PersonLoginDto dto)
    {
        return new Person
        {
            Email = dto.Email,
            Password = dto.Password,
        };
    }

    public PersonDto ToDto(Person person)
    {
        return new PersonDto
        {
            Id = person.Id,
            FirstName = person.FirstName,
            LastName = person.LastName,
        };
    }
}
