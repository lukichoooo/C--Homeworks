using System.IdentityModel.Tokens.Jwt;
using Core.Dtos;
using Core.Entities;
using Core.Exceptions.UserExceptions;
using Core.Interfaces;
using Infrastructure.Services;
using Microsoft.Extensions.Options;
using Moq;

namespace Tests.Infrastructure
{
    [TestFixture]
    public class AuthServiceTests
    {
        private IAuthService _auth;
        private IUserMapper _mapper;
        private IEncryptor _encryptor;
        private IJwtService _jwt;
        private readonly EncryptorSettings _encryptorSettings = new()
        {
            Key = Convert.FromBase64String("MDEyMzQ1Njc4OWFiY2RlZjAxMjM0NTY3ODlhYmNkZWY="),
            IV = Convert.FromBase64String("bXlJbml1VmVjdG9yMTIzNA==")
        };
        private readonly JwtSettings _jwtSettings = new()
        {
            Key = "IAmAVeryStrongKeyTrustMeBro:342042042069696969",
            Issuer = "me",
            Audience = "ppl",
            DurationInMinutes = 20
        };

        [OneTimeSetUp]
        public void BeforeAll()
        {
            _mapper = new UserMapper();
            var encryptOptions = Options.Create(_encryptorSettings);
            _encryptor = new Encryptor(encryptOptions);
            var jwtOptions = Options.Create(_jwtSettings);
            _jwt = new JwtService(jwtOptions);
        }

        private IAuthService CreateAuthService(IUserRepo mock)
            => new AuthService(mock, _mapper, _encryptor, _jwt);

        public static IEnumerable<LoginRequest> LoginRequests()
        {
            yield return new LoginRequest("user", "myemail@expml.com", "myPassbrah");
            yield return new LoginRequest("admin", "admin@example.com", "12345brah");
        }

        public static IEnumerable<RegisterRequest> RegisterRequests()
        {
            yield return new RegisterRequest(
                    "Exmp",
                    "Exmp",
                    "Exmp",
                    "Exmp",
                    DateTime.UnixEpoch,
                    1000,
                    "MyPass"
                    );
        }


        [Test, TestCaseSource(nameof(LoginRequests))]
        public async Task Login_Success(LoginRequest login)
        {
            var mock = new Mock<IUserRepo>();
            mock.Setup(r => r.GetUserByEmailAsync(login.Email))
                .ReturnsAsync(() => new User
                {
                    UserName = login.UserName,
                    Email = login.Email,
                    Password = _encryptor.Encrypt(login.Password)
                });
            _auth = CreateAuthService(mock.Object);

            AuthResponse res = await _auth.LoginAsync(login);
            string rawToken = res.Token;
            JwtSecurityToken token = new JwtSecurityTokenHandler().ReadJwtToken(rawToken);

            Assert.That(token, Is.Not.Null);
            // TODO Jwt Tests
        }


        [Test, TestCaseSource(nameof(LoginRequests))]
        public async Task Login_NotFound_Throws(LoginRequest login)
        {
            var mock = new Mock<IUserRepo>();
            mock.Setup(r => r.GetUserByEmailAsync(login.Email))
                .ReturnsAsync(() => null);
            _auth = CreateAuthService(mock.Object);

            Assert.ThrowsAsync<UserNotFoundException>(async () =>
                     await _auth.LoginAsync(login));
        }


        [Test, TestCaseSource(nameof(LoginRequests))]
        public async Task Login_WrongPassword_Throws(LoginRequest login)
        {
            var mock = new Mock<IUserRepo>();
            mock.Setup(r => r.GetUserByEmailAsync(login.Email))
                .ReturnsAsync(() => new User
                {
                    UserName = login.UserName,
                    Email = login.Email,
                    Password = _encryptor.Encrypt(login.Password + "WRONG!")
                });
            _auth = CreateAuthService(mock.Object);

            Assert.ThrowsAsync<UserWrongCredentialsException>(async () =>
                     await _auth.LoginAsync(login));
        }


        [Test, TestCaseSource(nameof(RegisterRequests))]
        public async Task Register_Success(RegisterRequest register)
        {
            var mock = new Mock<IUserRepo>();
            mock.Setup(r => r.GetUserByEmailAsync(register.Email))
                .ReturnsAsync(() => null);
            _auth = CreateAuthService(mock.Object);

            AuthResponse res = await _auth.RegisterAsync(register);
            string rawToken = res.Token;
            JwtSecurityToken token = new JwtSecurityTokenHandler().ReadJwtToken(rawToken);

            Assert.That(token, Is.Not.Null);
            // TODO Jwt Tests
        }


        [Test, TestCaseSource(nameof(RegisterRequests))]
        public async Task Register_Exists_Throws(RegisterRequest register)
        {
            var mock = new Mock<IUserRepo>();
            mock.Setup(r => r.GetUserByEmailAsync(register.Email))
                .ReturnsAsync(() => new User
                {
                    UserName = register.UserName,
                    Email = register.Email,
                    Password = _encryptor.Encrypt(register.Password)
                });
            _auth = CreateAuthService(mock.Object);

            Assert.ThrowsAsync<UserAlreadyExistsException>(async () =>
                    await _auth.RegisterAsync(register));
        }

    }
}
