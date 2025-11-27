using Core.Dtos;
using Core.Exceptions.UserExceptions;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Presentation.Controllers;

namespace Tests.Presentation
{
    [TestFixture]
    public class AuthControllerTests
    {

        private AuthController _controller;
        private Mock<IAuthService> _serviceMock;

        [SetUp]
        public void Setup()
        {
            _serviceMock = new Mock<IAuthService>();
            _controller = new AuthController(_serviceMock.Object);
        }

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
        public async Task Login_Success_ReturnsToken(LoginRequest login)
        {
            var expected = new AuthResponse("fake-jwt-token");
            _serviceMock.Setup(s => s.LoginAsync(login))
                            .ReturnsAsync(expected);

            var res = await _controller.LoginAsync(login) as OkObjectResult;

            Assert.That(res, Is.Not.Null);
            Assert.That(res.Value, Is.EqualTo(expected));
            Assert.That(res.StatusCode, Is.EqualTo(200));
            _serviceMock.Verify(s => s.LoginAsync(login), Times.Once());
        }


        [Test, TestCaseSource(nameof(LoginRequests))]
        public async Task Login_UserNotFound_Throws(LoginRequest login)
        {
            _serviceMock.Setup(s => s.LoginAsync(login))
                .ThrowsAsync(new UserNotFoundException());

            Assert.ThrowsAsync<UserNotFoundException>(async () =>
                    await _controller.LoginAsync(login));
            _serviceMock.Verify(s => s.LoginAsync(login), Times.Once());
        }


        [Test, TestCaseSource(nameof(LoginRequests))]
        public async Task Login_WrongPassword_Throws(LoginRequest login)
        {
            _serviceMock.Setup(s => s.LoginAsync(login))
                .ThrowsAsync(new UserWrongCredentialsException());

            Assert.ThrowsAsync<UserWrongCredentialsException>(async () =>
                    await _controller.LoginAsync(login));
            _serviceMock.Verify(s => s.LoginAsync(login), Times.Once());
        }


        [Test, TestCaseSource(nameof(RegisterRequests))]
        public async Task Register_Success(RegisterRequest register)
        {
            var expected = new AuthResponse("fake-jwt-token");
            _serviceMock.Setup(s => s.RegisterAsync(register))
                .ReturnsAsync(expected);

            var res = await _controller.RegisterAsync(register) as OkObjectResult;

            Assert.That(res.Value, Is.EqualTo(expected));
            Assert.That(res.StatusCode, Is.EqualTo(200));
            _serviceMock.Verify(s => s.RegisterAsync(register), Times.Once());
        }



        [Test, TestCaseSource(nameof(RegisterRequests))]
        public async Task Register_Exists_Throws(RegisterRequest register)
        {
            var expected = new AuthResponse("fake-jwt-token");
            _serviceMock.Setup(s => s.RegisterAsync(register))
                .ThrowsAsync(new UserAlreadyExistsException());

            Assert.ThrowsAsync<UserAlreadyExistsException>(async () =>
                    await _controller.RegisterAsync(register));
            _serviceMock.Verify(s => s.RegisterAsync(register), Times.Once());
        }

    }
}
