using Core.Dtos;
using Core.Exceptions.UserExceptions;
using Core.Interfaces;

namespace Infrastructure.Services
{
    public class AuthService(IUserRepo repo, IUserMapper mapper, IEncryptor encryptor, IJwtService jwt) : IAuthService
    {
        private readonly IUserRepo _repo = repo;
        private readonly IUserMapper _mapper = mapper;
        private readonly IEncryptor _encryptor = encryptor;
        private readonly IJwtService _jwt = jwt;

        public async Task<AuthResponse> LoginAsync(LoginRequest login)
        {
            var user = await _repo.GetUserByEmailAsync(login.Email);
            if (user is null)
                throw new UserNotFoundException($"User not found with EMAIL={login.Email}");
            if (login.Password != _encryptor.Decrypt(user.Password))
                throw new UserWrongCredentialsException($"Wrong Password={login.Password}");
            return new AuthResponse(_jwt.GenerateToken(user));
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest register)
        {
            var user = await _repo.GetUserByEmailAsync(register.Email);
            if (user is not null)
                throw new UserAlreadyExistsException($"Email={register.Email} already in use.");
            user = _mapper.ToUser(register);
            user.Password = _encryptor.Encrypt(user.Password);
            await _repo.AddUserAsync(user);
            return new AuthResponse(_jwt.GenerateToken(user));
        }
    }
}
