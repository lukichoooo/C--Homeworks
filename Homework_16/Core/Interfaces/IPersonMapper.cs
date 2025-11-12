using Core.Dtos;
using Core.Entities;

namespace Core.Interfaces;

public interface IPersonMapper
{
    Person ToPersonAutoId(PersonCreateDto personCreateDto);
    Person ToPerson(PersonDto personUpdateDto);
    PersonDto ToDto(Person person);
}
