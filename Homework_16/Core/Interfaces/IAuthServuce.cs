using Core.Dtos;

namespace Core.Interfaces;

public interface IAuthService
{
    Task<string> Login(PersonLoginDto personLoginDto);
    Task<string> Register(PersonRegisterDto personRegisterDto);
}
