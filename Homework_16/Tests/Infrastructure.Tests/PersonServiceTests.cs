using Core.Dtos;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Infrastructure.Services;
using Moq;

namespace Infrastructure.Tests;

[TestFixture]
public class PersonServiceTests
{

    [Test]
    public async Task Exists_Success()
    {
        const int id = 1;
        var mockRepo = new Mock<IPersonRepo>();
        mockRepo.Setup(r => r.ExistsAsync(id))
            .ReturnsAsync(true);

        IPersonService service = new PersonService(mockRepo.Object,
                new PersonMapper());

        var res = await service.Exists(id);
        var expected = true;

        Assert.That(res, Is.EqualTo(expected));
    }


    [Test]
    public async Task Exists_Fail()
    {
        const int id = 1;
        var mockRepo = new Mock<IPersonRepo>();
        mockRepo.Setup(r => r.ExistsAsync(id))
            .ReturnsAsync(false);

        IPersonService service = new PersonService(mockRepo.Object,
                new PersonMapper());

        var res = await service.Exists(id);
        var expected = false;

        Assert.That(res, Is.EqualTo(expected));
    }

    [Test]
    public async Task CreateAsync_Success()
    {
        var register = new PersonRegisterDto(
                "Luka",
                "LastName",
                "myemail",
                "password",
                Roles.User,
                "jobpos",
                1000,
                1.2,
                new Address
                {
                    Id = 1,
                    HomeNumber = "232132",
                    City = "adad",
                    Country = "cotre"
                });

        var mapper = new PersonMapper();
        var person = mapper.ToPerson(register);

        var mockRepo = new Mock<IPersonRepo>();
        mockRepo.Setup(r => r.CreateAsync(It.Is<Person>(p =>
            p.FirstName == register.FirstName &&
            p.LastName == register.LastName &&
            p.Email == register.Email
        ))).ReturnsAsync((Person p) => p);

        IPersonService service = new PersonService(mockRepo.Object,
                mapper);

        var expected = mapper.ToDto(person);

        var result = await service.CreateAsync(register);

        Assert.That(result.FirstName, Is.EqualTo(expected.FirstName));
        Assert.That(result.LastName, Is.EqualTo(expected.LastName));
        mockRepo.Verify(r => r.CreateAsync(It.IsAny<Person>()),
                Times.Once());
    }
}

