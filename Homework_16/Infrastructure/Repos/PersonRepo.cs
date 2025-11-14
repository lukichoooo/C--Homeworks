using System.Text.Json;
using Core.Dtos;
using Core.Entities;
using Core.Interfaces;

namespace Infrastructure.Repos;

public class PersonRepo : IPersonRepo
{
    private string _db_path = "../Data/persons.json";
    private string _id_count_Path = "../Data/id_count.txt";

    IPersonMapper _personMapper;

    public PersonRepo(IPersonMapper personMapper)
    {
        _personMapper = personMapper;

        if (!File.Exists(_db_path))
            File.WriteAllText(_db_path, "{}");
        if (!File.Exists(_id_count_Path))
            File.WriteAllText(_id_count_Path, "0");
    }

    public async Task<bool> ExistsAsync(int id)
    {
        Dictionary<int, Person> persons = await GetAllAsync();
        return persons.ContainsKey(id);
    }

    public async Task<Person> GetByIdAsync(int id)
    {
        Dictionary<int, Person> persons = await GetAllAsync();
        return persons[id];
    }

    public async Task<Person> CreateAsync(Person person)
    {
        Dictionary<int, Person> persons = await GetAllAsync();
        person.Id = await getAndIncrementId();
        persons[person.Id] = person;
        await SaveAllAsync(persons);
        return person;
    }

    private async Task<int> getAndIncrementId()
    {
        string txt = await File.ReadAllTextAsync(_id_count_Path);
        int id = string.IsNullOrWhiteSpace(txt) ? 0 : int.Parse(txt);
        id++;
        await File.WriteAllTextAsync(_id_count_Path, id.ToString());
        return id;
    }

    public async Task<Person> DeleteAsync(int id)
    {
        Dictionary<int, Person> persons = await GetAllAsync();
        Person person = persons[id];
        persons.Remove(id);
        await SaveAllAsync(persons);
        return person;
    }

    public async Task<Person> UpdateAsync(Person person)
    {
        PersonDto personDto = _personMapper.ToDto(person);
        Dictionary<int, Person> persons = await GetAllAsync();
        update(persons[personDto.Id], personDto);
        await SaveAllAsync(persons);
        return persons[personDto.Id];
    }

    private void update(Person person, PersonDto newPerson)
    {
        person.FirstName = newPerson.FirstName;
        person.LastName = newPerson.LastName;
    }

    public async Task<Dictionary<int, Person>> GetAllAsync()
    {
        string json = await File.ReadAllTextAsync(_db_path);
        if (string.IsNullOrWhiteSpace(json))
            return new Dictionary<int, Person>();

        return JsonSerializer.Deserialize<Dictionary<int, Person>>(json) ??
               new Dictionary<int, Person>();
    }

    public async Task SaveAllAsync(Dictionary<int, Person> persons)
    {
        string json = JsonSerializer.Serialize(persons);
        await File.WriteAllTextAsync(_db_path, json);
    }


    public async Task<Person?> GetByEmailAsync(string email)
    {
        string json = await File.ReadAllTextAsync(_db_path);
        var personsDict = JsonSerializer.Deserialize<Dictionary<int, Person>>(json)
                          ?? new Dictionary<int, Person>();

        return personsDict.Values.FirstOrDefault(x => x.Email == email);
    }

}
