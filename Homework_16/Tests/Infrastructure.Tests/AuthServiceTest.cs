using Core.Dtos;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Infrastructure.Services;
using Moq;

namespace Infrastructure.Tests;

[TestFixture]
public class AuthServiceTest
{

    [Test]
    public async Task Login_Exists_Success()
    {
        var login = new PersonLoginDto("myemail", "password");
        var token = "yourTokenBigBoy";

        var mockRepo = new Mock<IPersonRepo>();
        mockRepo.Setup(r => r.GetByEmailAsync(login.Email))
            .ReturnsAsync(new Person
            {
                Email = login.Email,
                Password = login.Password
            });

        var mockJwt = new Mock<IJwtService>();
        mockJwt.Setup(j => j.GenerateToken(It.IsAny<Person>()))
               .Returns(token);

        IAuthService _authService = new AuthService(mockRepo.Object, mockJwt.Object,
                new PersonMapper());

        var expected = token;

        var res = await _authService.Login(login);

        Assert.That(res, Is.Not.Null);
        Assert.That(res, Is.EqualTo(token));
    }


    [Test]
    public async Task Login_Exists_Throws()
    {
        var login = new PersonLoginDto("myemail", "password");
        var token = "yourTokenBigBoy";

        var mockRepo = new Mock<IPersonRepo>();
        mockRepo.Setup(r => r.GetByEmailAsync(login.Email))
            .ReturnsAsync((Person)null);

        var mockJwt = new Mock<IJwtService>();
        mockJwt.Setup(j => j.GenerateToken(It.IsAny<Person>()))
               .Returns(token);

        IAuthService _authService = new AuthService(mockRepo.Object, mockJwt.Object,
                new PersonMapper());

        Assert.ThrowsAsync<KeyNotFoundException>(async () => await _authService.Login(login));
    }

    [Test]
    public async Task Login_WrongPass_Throws()
    {
        var login = new PersonLoginDto("myemail", "password");
        var loginWrongPass = new PersonLoginDto("myemail", "Opsiseeee");
        var token = "yourTokenBigBoy";

        var mockRepo = new Mock<IPersonRepo>();
        mockRepo.Setup(r => r.GetByEmailAsync(login.Email))
            .ReturnsAsync(new Person
            {
                Email = login.Email,
                Password = login.Password
            });

        var mockJwt = new Mock<IJwtService>();
        mockJwt.Setup(j => j.GenerateToken(It.IsAny<Person>()))
               .Returns(token);

        IAuthService _authService = new AuthService(mockRepo.Object, mockJwt.Object,
                new PersonMapper());

        Assert.ThrowsAsync<ArgumentException>(async () => await _authService.Login(loginWrongPass));
    }


    [Test]
    public async Task Register_Success()
    {
        var register = new PersonRegisterDto(
        "name", "lastname", "myemail", "password", Roles.User, "jobpos",
        1000, 1.2, new Address
        {
            Id = 1,
            HomeNumber = "232132",
            City = "adad",
            Country = "cotre"
        });

        var token = "yourTokenBigBoy";

        var mockRepo = new Mock<IPersonRepo>();
        mockRepo.Setup(r => r.GetByEmailAsync(register.Email))
            .ReturnsAsync((Person)null);

        var mockJwt = new Mock<IJwtService>();
        mockJwt.Setup(j => j.GenerateToken(It.IsAny<Person>()))
               .Returns(token);

        IAuthService _authService = new AuthService(mockRepo.Object, mockJwt.Object,
                new PersonMapper());

        var expected = token;

        var res = await _authService.Register(register);

        Assert.That(res, Is.Not.Null);
        Assert.That(res, Is.EqualTo(token));
    }




    [Test]
    public async Task Register_Exists_Throws()
    {
        var register = new PersonRegisterDto(
        "name", "lastname", "myemail", "password", Roles.User, "jobpos",
        1000, 1.2, new Address
        {
            Id = 1,
            HomeNumber = "232132",
            City = "adad",
            Country = "cotre"
        });

        var token = "yourTokenBigBoy";

        var mapper = new PersonMapper();

        var mockRepo = new Mock<IPersonRepo>();
        mockRepo.Setup(r => r.GetByEmailAsync(register.Email))
            .ReturnsAsync(mapper.ToPerson(register));

        var mockJwt = new Mock<IJwtService>();

        IAuthService _authService = new AuthService(mockRepo.Object, mockJwt.Object,
                mapper);

        var expected = token;

        Assert.ThrowsAsync<ArgumentException>(async () => await _authService.Register(register));
    }

}
