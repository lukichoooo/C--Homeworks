using System.IdentityModel.Tokens.Jwt;
using Core.Dtos;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Infrastructure.Services;
using Microsoft.Extensions.Options;

namespace Tests.Infrastructure
{
    [TestFixture]
    public class JwtServiceTests
    {
        private readonly JwtSettings _settings = new()
        {
            Key = "IAmAVeryStrongKeyTrustMeBro:342042042069696969",
            Issuer = "me",
            Audience = "ppl",
            DurationInMinutes = 20
        };
        private IJwtService _service;

        [OneTimeSetUp]
        public void BeforeAll()
        {
            var fakeOps = Options.Create(_settings);
            _service = new JwtService(fakeOps);
        }

        [TestCase(2, RoleType.User)]
        [TestCase(1, RoleType.Accountant)]
        [TestCase(3, RoleType.Admin)]
        public void GenerateToken_Success(int id, RoleType role)
        {
            User user = new()
            {
                Id = id,
                Role = role,
            };

            JwtSecurityTokenHandler handler = new();
            var tokenString = _service.GenerateToken(user);
            JwtSecurityToken token = handler.ReadJwtToken(tokenString);

            Assert.That(token, Is.Not.Null);
            // TODO
        }
    }
}
