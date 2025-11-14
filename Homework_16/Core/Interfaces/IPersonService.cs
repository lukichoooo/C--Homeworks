using Core.Dtos;
using Core.Entities;

namespace Core.Interfaces;

public interface IPersonService
{
    Task<bool> Exists(int id);
    Task<List<PersonDto>> GetAllAsync();
    Task<PersonDto> GetByIdAsync(int id);
    Task<PersonDto> CreateAsync(PersonRegisterDto personCreateDto);
    Task<PersonDto> UpdateAsync(PersonDto personUpdateDto);
    Task<PersonDto> DeleteAsync(int id);
    Task<List<PersonDto>> GetFilteredAsync(string country, string city);
}
