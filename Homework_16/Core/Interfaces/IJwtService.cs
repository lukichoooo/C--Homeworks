using Core.Entities;

namespace Core.Interfaces;

public interface IJwtService
{
    string GenerateToken(Person person);
}
