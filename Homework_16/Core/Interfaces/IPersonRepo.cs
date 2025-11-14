using Core.Entities;

namespace Core.Interfaces;

public interface IPersonRepo
{
    public Task<bool> ExistsAsync(int id);
    public Task<Person?> GetByEmailAsync(string email);
    public Task<Person> GetByIdAsync(int id);
    public Task<Person> CreateAsync(Person person);
    public Task<Person> UpdateAsync(Person person);
    public Task<Person> DeleteAsync(int id);
    public Task<Dictionary<int, Person>> GetAllAsync();
    public Task SaveAllAsync(Dictionary<int, Person> persons);
}
