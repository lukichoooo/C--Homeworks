using Core.Dtos;
using Core.Entities;
using Core.Interfaces;

namespace Infrastructure.Services;

public class PersonMapper : IPersonMapper
{
    int idCount = 0;

    public Person ToPerson(PersonDto personUpdateDto)
    {
        return new Person
        {
            Id = personUpdateDto.Id,
            FirstName = personUpdateDto.FirstName,
            LastName = personUpdateDto.LastName,
        };
    }

    public Person ToPerson(PersonCreateDto personCreateDto)
    {
        return new Person
        {
            Id = Interlocked.Increment(ref idCount),
            CreateDate = personCreateDto.CreateDate,
            FirstName = personCreateDto.FirstName,
            LastName = personCreateDto.LastName,
            JobPosition = personCreateDto.JobPosition,
            Salary = personCreateDto.Salary,
            WorkExperience = personCreateDto.WorkExperience,
            PersonAddress = personCreateDto.PersonAddress,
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
