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

    public async Task<bool> Exists(int id)
    {
        Dictionary<int, Person> persons = await GetAll();
        return persons.ContainsKey(id);
    }

    public async Task<Person> GetById(int id)
    {
        Dictionary<int, Person> persons = await GetAll();
        return persons[id];
    }

    public async Task<Person> Create(Person person)
    {
        Dictionary<int, Person> persons = await GetAll();
        person.Id = await getAndIncrementId();
        persons[person.Id] = person;
        await SaveAll(persons);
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

    public async Task<Person> Delete(int id)
    {
        Dictionary<int, Person> persons = await GetAll();
        Person person = persons[id];
        persons.Remove(id);
        await SaveAll(persons);
        return person;
    }

    public async Task<Person> Update(Person person)
    {
        PersonDto personDto = _personMapper.ToDto(person);
        Dictionary<int, Person> persons = await GetAll();
        update(persons[personDto.Id], personDto);
        await SaveAll(persons);
        return persons[personDto.Id];
    }

    private void update(Person person, PersonDto newPerson)
    {
        person.FirstName = newPerson.FirstName;
        person.LastName = newPerson.LastName;
    }

    public async Task<Dictionary<int, Person>> GetAll()
    {
        string json = await File.ReadAllTextAsync(_db_path);
        if (string.IsNullOrWhiteSpace(json))
            return new Dictionary<int, Person>();

        return JsonSerializer.Deserialize<Dictionary<int, Person>>(json)
            ?? new Dictionary<int, Person>();
    }

    public async Task SaveAll(Dictionary<int, Person> persons)
    {
        string json = JsonSerializer.Serialize(persons);
        await File.WriteAllTextAsync(_db_path, json);
    }
}
