using Core.Dtos;
using Core.Entities;
using Core.Interfaces;

namespace Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IPersonRepo _personRepo;
    private readonly IJwtService _jwtService;
    private readonly IPersonMapper _personMapper;

    public AuthService(IPersonRepo personRepo, IJwtService jwtService, IPersonMapper personMapper)
    {
        _personRepo = personRepo;
        _jwtService = jwtService;
        _personMapper = personMapper;
    }


    public async Task<string> Login(PersonLoginDto personLoginDto)
    {
        Person? person = await _personRepo.GetByEmailAsync(personLoginDto.Email);
        if (person == null)
            throw new KeyNotFoundException("Person not found");
        if (person.Password != personLoginDto.Password)
            throw new ArgumentException("Incorrect password");

        return _jwtService.GenerateToken(person);
    }

    public async Task<string> Register(PersonRegisterDto personRegisterDto)
    {
        Person? person = await _personRepo.GetByEmailAsync(personRegisterDto.Email);
        if (person != null)
            throw new ArgumentException("Person already exists");

        var newPerson = _personMapper.ToPerson(personRegisterDto);
        return _jwtService.GenerateToken(await _personRepo.CreateAsync(newPerson));
    }
}
