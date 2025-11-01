using Core.Dtos;
using Core.Entities;

namespace Core.Interfaces;

public interface IPersonMapper
{
    Person ToPerson(PersonCreateDto personCreateDto);
    Person ToPerson(PersonDto personUpdateDto);
    PersonDto ToDto(Person person);
}
