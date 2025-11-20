using Core.Entities;
using Core.Interfaces;
using Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repos;

public class PersonRepoDB : IPersonRepo
{
    private readonly PersonContext _context;

    public PersonRepoDB(PersonContext context) { _context = context; }

    public async Task<Dictionary<int, Person>> GetAllAsync()
    {
        return await _context.Persons.ToDictionaryAsync(p => p.Id);
    }

    public async Task<Person?> GetByIdAsync(int id) => await _context.Persons.FindAsync(id);

    public async Task<Person> CreateAsync(Person person)
    {
        await _context.Persons.AddAsync(person);
        await _context.SaveChangesAsync();
        return person;
    }

    public async Task<Person> UpdateAsync(Person person)
    {
        var existing = await _context.Persons.FindAsync(person.Id);
        if (existing == null)
            throw new KeyNotFoundException("Person not found");

        existing.FirstName = person.FirstName;
        existing.LastName = person.LastName;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<Person> DeleteAsync(int id)
    {
        var existing = await _context.Persons.FindAsync(id);
        if (existing == null)
            throw new KeyNotFoundException("Person not found");

        _context.Persons.Remove(existing);

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> ExistsAsync(int id) => await _context.Persons.AnyAsync(p => p.Id == id);

    public async Task SaveAllAsync(Dictionary<int, Person> persons)
    {
        await _context.Persons.AddRangeAsync(persons.Values);
        await _context.SaveChangesAsync();
    }

    public async Task<Person?> GetByEmailAsync(string email)
        => await _context.Persons.FirstOrDefaultAsync(p => p.Email == email);

}
