using System.Collections.Generic;
using System.Linq;
using Core.Dtos;
using Core.Entities;
using Core.Interfaces;

namespace Infrastructure.Services;

public class PersonService : IPersonService
{
    private readonly IPersonRepo _personRepo;
    private readonly IPersonMapper _personMapper;

    public PersonService(IPersonRepo personRepo, IPersonMapper personMapper)
    {
        _personRepo = personRepo;
        _personMapper = personMapper;
    }

    public Task<bool> Exists(int id)
    {
        return _personRepo.Exists(id);
    }

    public async Task<PersonDto> CreateAsync(PersonCreateDto personCreateDto)
    {
        Person person = _personMapper.ToPerson(personCreateDto);
        return _personMapper.ToDto(await _personRepo.Create(person));
    }

    public async Task<PersonDto> DeleteAsync(int id)
    {
        return _personMapper.ToDto(await _personRepo.Delete(id));
    }

    public async Task<List<PersonDto>> GetAllAsync()
    {
        Dictionary<int, Person> persons = await _personRepo.GetAll();
        List<Person> personList = persons.Values.ToList();
        return personList.Select(_personMapper.ToDto).ToList();
    }

    public async Task<PersonDto> GetByIdAsync(int id)
    {
        Person person = await _personRepo.GetById(id);
        return _personMapper.ToDto(person);
    }

    public async Task<PersonDto> UpdateAsync(PersonDto dto)
    {
        Person person = _personMapper.ToPerson(dto);
        if ((await _personRepo.Exists(person.Id)) == false)
            throw new ArgumentException("Person not found");
        return _personMapper.ToDto(await _personRepo.Update(person));
    }

    public async Task<List<PersonDto>> GetFilteredAsync(string country, string city)
    {
        Dictionary<int, Person> persons = await _personRepo.GetAll();
        return persons
            .Values.Where((x) => x.PersonAddress.Country == country && x.PersonAddress.City == city)
            .Select(_personMapper.ToDto)
            .ToList();
    }
}
