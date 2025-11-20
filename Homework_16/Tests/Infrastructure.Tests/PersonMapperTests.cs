using Core.Entities;
using Core.Dtos;
using Core.Interfaces;
using Infrastructure.Contexts;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using Core.Enums;

namespace Tests.Infrastructure;

[TestFixture]
public class PersonMapperTests
{
    private IPersonMapper _mapper;

    [SetUp]
    public void BeforeEach()
    {
        _mapper = new PersonMapper();
    }

    [Test]
    public void ToPerson_From_PersonDto_MapsCorrectly()
    {
        var dto = new PersonDto
        {
            Id = 1,
            FirstName = "Luka",
            LastName = "Khundadze"
        };

        var expected = new Person
        {
            Id = dto.Id,
            FirstName = dto.FirstName,
            LastName = dto.LastName
        };

        var result = _mapper.ToPerson(dto);

        Assert.That(result, Is.Not.Null);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void ToPerson_From_PersonRegisterDto_MapsCorrectly()
    {
        var dto = new PersonRegisterDto(
                "Luka",
                "Khundadze",
                "MyEmail@hafha.com",
                "Password1234!",
                Roles.Admin,
                "Workah",
                1000,
                2.2,
                new Address()
                {
                    City = "TBilisi",
                    Country = "Georgia",
                    HomeNumber = "432",
                    Id = 2
                });

        var expected = new Person
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Password = dto.Password,
            Role = dto.Role,
            JobPosition = dto.JobPosition,
            Salary = dto.Salary,
            WorkExperience = dto.WorkExperience,
            PersonAddress = dto.PersonAddress
        };

        var result = _mapper.ToPerson(dto);


        Assert.That(result, Is.Not.Null);
        Assert.That(result, Is.EqualTo(expected));
        Assert.That(result.PersonAddress, Is.EqualTo(expected.PersonAddress));
    }

    [Test]
    public void ToPerson_From_PersonLoginDto_MaosCorrectly()
    {
        var dto = new PersonLoginDto(
            "MyEmail@hafha.com",
            "Password1234!");

        var expected = new Person
        {
            Email = dto.Email,
            Password = dto.Password
        };

        var result = _mapper.ToPerson(dto);


        Assert.That(result, Is.Not.Null);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void ToDto_From_Person_MapsCorrectly()
    {
        var person = new Person
        {
            Id = 1,
            FirstName = "Luka",
            LastName = "lukasSecretLastName"
        };

        var expected = new PersonDto
        {
            Id = person.Id,
            FirstName = person.FirstName,
            LastName = person.LastName
        };

        var result = _mapper.ToDto(person);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Id, Is.EqualTo(expected.Id));
        Assert.That(result.FirstName, Is.EqualTo(expected.FirstName));
        Assert.That(result.LastName, Is.EqualTo(expected.LastName));
    }

}
