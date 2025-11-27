using Core.Dtos;

namespace Core.Interfaces
{
    public interface IAuthService
    {
        public Task<AuthResponse> LoginAsync(LoginRequest login);
        public Task<AuthResponse> RegisterAsync(RegisterRequest register);
    }
}
