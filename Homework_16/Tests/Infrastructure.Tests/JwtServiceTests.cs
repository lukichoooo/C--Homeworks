using System.IdentityModel.Tokens.Jwt;
using System.Runtime;
using System.Security.Claims;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Core.Settings;
using Infrastructure.Services;

namespace Infrastructure.Tests;

[TestFixture]
public class JwtServiceTests
{
    private readonly JwtSettings _settings = new JwtSettings
    {
        Key = "key12231233311112233morebitsplssss",
        Audience = "audience",
        Issuer = "issuer",
        ExpireMinutes = 10
    };

    private IJwtService _service;

    [SetUp]
    public void BeforeEach()
    {
        _service = new JwtService(_settings);
    }


    [TestCase(1, "example.com", "Password1234!", Roles.User)]
    [TestCase(1, "aifjwofijw.com", "passy22!", Roles.User)]
    [TestCase(22, "example.com", "Password1234!", Roles.Admin)]
    public void GenerateToken_Success(int id, string email, string password,
            Roles role)
    {
        var person = new Person
        {
            Id = id,
            Email = email,
            Password = password,
            Role = role,
            JobPosition = "Workah",
            Salary = 1000,
            WorkExperience = 1.2,
            PersonAddress = new Address()
            {
                City = "TBilisi",
                Country = "Georgia",
                HomeNumber = "432",
                Id = 2
            }
        };

        var res = _service.GenerateToken(person);

        // token = string you generated
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(res);

        // Access claims
        var resUserId = jwtToken.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value;
        var resEmail = jwtToken.Claims.First(c => c.Type == ClaimTypes.Email).Value;
        var resRole = jwtToken.Claims.First(c => c.Type == ClaimTypes.Role).Value;

        Assert.That(resUserId, Is.EqualTo(person.Id.ToString()));
        Assert.That(resEmail, Is.EqualTo(person.Email));
        Assert.That(resRole, Is.EqualTo(person.Role.ToString()));
    }




    [TestCase(1, "example.com", "Password1234!", Roles.User)]
    [TestCase(1, "aifjwofijw.com", "passy22!", Roles.User)]
    [TestCase(22, "example.com", "Password1234!", Roles.Admin)]
    public void GenerateToken_Fail(int id, string email, string password,
            Roles role)
    {
        var person = new Person
        {
            Id = id,
            Email = email,
            Password = password,
            Role = role,
            JobPosition = "Workah",
            Salary = 1000,
            WorkExperience = 1.2,
            PersonAddress = new Address()
            {
                City = "TBilisi",
                Country = "Georgia",
                HomeNumber = "432",
                Id = 2
            }
        };

        var fakePerson = new Person
        {
            Id = id + 1,
            Email = email + "fake",
            Password = password + "fake",
            Role = role,
            JobPosition = "Workah",
            Salary = 1000,
            WorkExperience = 1.2,
            PersonAddress = new Address()
            {
                City = "TBilisi",
                Country = "Georgia",
                HomeNumber = "432",
                Id = 2
            }
        };

        var res = _service.GenerateToken(fakePerson);

        // token = string you generated
        var handler = new JwtSecurityTokenHandler();
        var jwtToken = handler.ReadJwtToken(res);

        // Access claims
        var resUserId = jwtToken.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value;
        var resEmail = jwtToken.Claims.First(c => c.Type == ClaimTypes.Email).Value;
        var resRole = jwtToken.Claims.First(c => c.Type == ClaimTypes.Role).Value;

        Assert.That(resUserId, Is.Not.EqualTo(person.Id.ToString()));
        Assert.That(resEmail, Is.Not.EqualTo(person.Email));
    }

}
