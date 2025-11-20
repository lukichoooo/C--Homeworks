using Core.Entities;
using Core.Interfaces;
using Infrastructure.Contexts;
using Infrastructure.Repos;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;

namespace Tests.Infrastructure;

[TestFixture]
public class PersonRepoDbTests
{
    private PersonContext _context;
    private IPersonRepo _repo;

    [SetUp]
    public void BeforeAll()
    {
        var options = new DbContextOptionsBuilder<PersonContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new PersonContext(options);
        _repo = new PersonRepoDB(_context);
    }


    [TearDownAttribute]
    public async Task AfterAll()
    {
        await _context.DisposeAsync();
    }


    private Person createTestPerson(int id = 1, string firstName = "Test", string lastName = "Test")
        => new Person
        {
            Id = id,
            Email = firstName + lastName + "@example.com",
            FirstName = firstName,
            LastName = lastName,
            JobPosition = "work",
            Password = "Epicpass1234!",
        };



    [Test]
    public async Task GetAllAsync_Exists_Success()
    {
        var people = new List<Person>
        {
            createTestPerson(1),
            createTestPerson(2),
            createTestPerson(3),
        };

        foreach (var p in people)
            await _repo.CreateAsync(p);

        var result = (await _repo.GetAllAsync()).Values.ToList();
        Assert.That(result, Is.Not.Null);
        Assert.That(result, Is.EquivalentTo(people));
    }


    [Test]
    public async Task GetAllAsync_Exists_Fail()
    {
        var result = (await _repo.GetAllAsync()).Values.ToList();
        Assert.That(result, Is.Not.Null);
        Assert.That(result, Is.Empty);
    }


    [TestCase]
    public async Task ExistsAsync_Exists_Success()
    {
        var people = new List<Person>
        {
            createTestPerson(1),
            createTestPerson(2),
            createTestPerson(3),
        };

        foreach (var p in people)
            await _repo.CreateAsync(p);

        var result = (await _repo.GetAllAsync()).Values.ToList();
        Assert.That(result, Is.Not.Null);
        foreach (var p in people)
        {
            var res = await _repo.ExistsAsync(p.Id);
            Assert.That(res, Is.True);
        }
    }


    [TestCase]
    public async Task ExistsAsync_Exists_Fail()
    {

        var result = (await _repo.GetAllAsync()).Values.ToList();
        Assert.That(result, Is.Not.Null);
        var res = await _repo.ExistsAsync(1);
        Assert.That(res, Is.False);
    }



    [TestCase]
    public async Task GetByIdAsync_Success()
    {
        int id = 1;
        var person = createTestPerson(id);
        await _repo.CreateAsync(person);

        var res = await _repo.GetByIdAsync(id);

        Assert.That(res, Is.Not.Null);
        Assert.That(res, Is.EqualTo(person));
    }


    [TestCase]
    public async Task GetByIdAsync_Fail()
    {
        int id = 1;
        var res = await _repo.GetByIdAsync(id);
        Assert.That(res, Is.Null);
    }


    [TestCase]
    public async Task CreateAsync_Success()
    {
        int id = 1;
        var person = createTestPerson(id);
        await _repo.CreateAsync(person);

        var res = await _repo.GetByIdAsync(id);
        Assert.That(res, Is.Not.Null);
        Assert.That(res, Is.EqualTo(person));
    }


    [TestCase]
    public async Task CreateAsync_Fail()
    {
        int id = 1;
        var person = createTestPerson(id);
        await _repo.CreateAsync(person);
        Assert.ThrowsAsync<ArgumentException>(async () => await _repo.CreateAsync(person));
    }


    [TestCase(1, "Luka", "Khundadze", "Lukicho", "khunda")]
    [TestCase(1, "Luka", "Khundadze", "Lukicho", "Khundadze")]
    public async Task UpdateAsync_Success(int id, string FirstName, string LastName,
            string updatedFirstName, string updatedLastName)
    {
        Person person = createTestPerson(id, FirstName, LastName);
        Person updatedPerosn = person;
        updatedPerosn.FirstName = updatedFirstName;
        updatedPerosn.LastName = updatedLastName;

        await _repo.CreateAsync(person);
        await _repo.UpdateAsync(updatedPerosn);
        var res = await _repo.GetByEmailAsync(person.Email);
        Assert.That(res, Is.Not.Null);
        Assert.That(res, Is.EqualTo(updatedPerosn));
    }


    [TestCase(1, "Luka", "Khundadze", "Lukicho", "khunda")]
    [TestCase(1, "Luka", "Khundadze", "Lukicho", "Khundadze")]
    public async Task UpdateAsync_NotFound_Fail(int id, string FirstName, string LastName,
            string updatedFirstName, string updatedLastName)
    {
        Person person = createTestPerson(id, FirstName, LastName);
        Person updatedPerosn = person;
        updatedPerosn.FirstName = updatedFirstName;
        updatedPerosn.LastName = updatedLastName;

        Assert.ThrowsAsync<KeyNotFoundException>(async () =>
        await _repo.UpdateAsync(updatedPerosn)
         );
        var res = await _repo.GetByEmailAsync(person.Email);

        Assert.That(res, Is.Null);
    }


    [TestCase]
    public async Task DeleteAsync_Success()
    {
        const int id = 1;
        var person = createTestPerson(id);
        await _repo.CreateAsync(person);
        var res = await _repo.DeleteAsync(id);

        Assert.That(res, Is.Not.Null);
        Assert.That(res, Is.EqualTo(person));
    }


    [TestCase]
    public async Task DeleteAsync_NotFound_Fail()
    {
        int id = 1;
        Assert.ThrowsAsync<KeyNotFoundException>(async () => await _repo.DeleteAsync(id));
    }
}




