using Core.Entities;

namespace Core.Interfaces
{
    public interface IJwtService
    {
        public string GenerateToken(User user);
    }
}
