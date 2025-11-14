using Core.Dtos;
using Core.Entities;

namespace Core.Interfaces;

public interface IPersonMapper
{
    Person ToPerson(PersonDto dto);
    Person ToPerson(PersonLoginDto dto);
    Person ToPerson(PersonRegisterDto dto);
    PersonDto ToDto(Person person);
}
