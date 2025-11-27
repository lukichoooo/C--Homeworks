using Core.Dtos;
using Core.Entities;
using Core.Exceptions.UserExceptions;
using Core.Interfaces;
using Infrastructure.Services;
using Moq;

namespace Tests.Infrastructure
{
    [TestFixture]
    public class UserServiceTests
    {
        private IUserService _service;
        private readonly IUserMapper _mapper = new UserMapper();

        private IUserService GenerateService(IUserRepo mock)
            => new UserService(mock, _mapper);

        [TestCase(new[] { 1, 2, 4 })]
        [TestCase(new int[] { })]
        public async Task GetAllUsersAsync_Success(int[] ids)
        {
            var repoMock = new Mock<IUserRepo>();
            repoMock.Setup(r => r.GetAllUsersAsync())
                .ReturnsAsync(() => ids.Select(
                        id => new User { Id = id, FirstName = "f", LastName = "l" }
                    ));
            _service = GenerateService(repoMock.Object);

            var res = await _service.GetAllUsersAsync();

            Assert.That(res, Is.Not.Null);
            Assert.That(res.Select(x => x.Id).Order(),
                     Is.EquivalentTo(ids.Order()));
            repoMock.Verify(r => r.GetAllUsersAsync(), Times.Once);
        }

        [TestCase("lukito", "Lastname")]
        [TestCase("belahlsa", "asdhad")]
        public async Task AddUserAsync_Success(string firstName, string lastName)
        {
            var repoMock = new Mock<IUserRepo>();
            repoMock.Setup(r => r.AddUserAsync(It.IsAny<User>()))
                    .ReturnsAsync((User u) => u);
            _service = GenerateService(repoMock.Object);
            var register = new RegisterRequest(
                    FirstName: firstName,
                    LastName: lastName,
                    UserName: firstName + lastName,
                    Email: firstName + lastName + "@exmpl.com",
                    BirthDate: DateTime.UnixEpoch,
                    Salary: 100,
                    Password: "ohhhyeahhh"
                );

            UserDetails res = await _service.AddUserAsync(register);

            Assert.That(res, Is.Not.Null);
            foreach (var prop in typeof(UserDetails).GetProperties())
            {
                var registerProp = typeof(RegisterRequest).GetProperty(prop.Name);
                if (registerProp is null)
                    continue;

                var expectedValue = registerProp.GetValue(register);
                var actualValue = prop.GetValue(res);

                Assert.That(actualValue, Is.EqualTo(expectedValue), prop.Name);
            }
            repoMock.Verify(r => r.AddUserAsync(It.IsAny<User>()), Times.Once);
        }

        [TestCase("lukito", "Lastname")]
        [TestCase("belahlsa", "asdhad")]
        public async Task AddUserAsync_Exists_Fail(string firstName, string lastName)
        {
            var repoMock = new Mock<IUserRepo>();
            repoMock.Setup(r => r.AddUserAsync(It.IsAny<User>()))
                    .ThrowsAsync(new UserAlreadyExistsException());
            _service = GenerateService(repoMock.Object);
            var register = new RegisterRequest(
                    FirstName: firstName,
                    LastName: lastName,
                    UserName: firstName + lastName,
                    Email: firstName + lastName + "@exmpl.com",
                    BirthDate: DateTime.UnixEpoch,
                    Salary: 100,
                    Password: "ohhhyeahhh"
                );

            Assert.ThrowsAsync<UserAlreadyExistsException>(async () =>
                    await _service.AddUserAsync(register));
            repoMock.Verify(r => r.AddUserAsync(It.IsAny<User>()), Times.Once());
        }


        [TestCase("brah@exmpl.com")]
        public async Task DeleteUserByEmailAsync_Success(string email)
        {
            var repoMock = new Mock<IUserRepo>();
            repoMock.Setup(r => r.DeleteUserByEmailAsync(email))
                .ReturnsAsync(() => new User { Email = email });
            _service = GenerateService(repoMock.Object);

            UserDetails res = await _service.DeleteUserByEmailAsync(email);

            Assert.That(res, Is.Not.Null);
            Assert.That(res.Email, Is.EqualTo(email));
            repoMock.Verify(r => r.DeleteUserByEmailAsync(email), Times.Once());
        }



        [TestCase("brah@exmpl.com")]
        public async Task DeleteUserByEmailAsync_Exists_Fail(string email)
        {
            var repoMock = new Mock<IUserRepo>();
            repoMock.Setup(r => r.DeleteUserByEmailAsync(email))
                    .ThrowsAsync(new UserNotFoundException());
            _service = GenerateService(repoMock.Object);

            Assert.ThrowsAsync<UserNotFoundException>(async () =>
                await _service.DeleteUserByEmailAsync(email));
            repoMock.Verify(r => r.DeleteUserByEmailAsync(email), Times.Once());
        }


        [TestCase(1)]
        public async Task GetUserById_Exists_Success(int id)
        {
            var repoMock = new Mock<IUserRepo>();
            repoMock.Setup(r => r.GetUserByIdAsync(id))
                .ReturnsAsync(() => new User { Id = id });
            _service = GenerateService(repoMock.Object);

            var res = await _service.GetUserByIdAsync(id);

            Assert.That(res, Is.Not.Null);
            Assert.That(res.Id, Is.EqualTo(id));
            repoMock.Verify(r => r.GetUserByIdAsync(id), Times.Once());
        }



        [TestCase(1)]
        public async Task GetUserById_NotFound_Throws(int id)
        {
            var repoMock = new Mock<IUserRepo>();
            repoMock.Setup(r => r.GetUserByIdAsync(id))
                .ReturnsAsync(() => null);
            _service = GenerateService(repoMock.Object);

            Assert.ThrowsAsync<UserNotFoundException>(async () =>
                    await _service.GetUserByIdAsync(id));
            repoMock.Verify(r => r.GetUserByIdAsync(id), Times.Once());
        }


        [TestCase(1)]
        public async Task UpdateUserDetailsAsync_Success(int id)
        {
            var repoMock = new Mock<IUserRepo>();
            repoMock.Setup(r => r.UpdateUserAsync(It.IsAny<User>()))
                    .ReturnsAsync((User u) => u);

            _service = GenerateService(repoMock.Object);

            var updatedDetails = _mapper.ToUserDetails(new User { Id = id });

            var res = await _service.UpdateUserDetailsAsync(updatedDetails);

            repoMock.Verify(
                r => r.UpdateUserAsync(It.IsAny<User>()),
                Times.Once()
            );
        }


        [TestCase(1)]
        public async Task UpdateUserDetailsAsync_NotFound_Throws(int id)
        {
            var repoMock = new Mock<IUserRepo>();
            repoMock.Setup(r => r.UpdateUserAsync(It.IsAny<User>()))
                .ThrowsAsync(new UserNotFoundException());
            _service = GenerateService(repoMock.Object);
            var userDetails = _mapper.ToUserDetails(new User { Id = id });

            Assert.ThrowsAsync<UserNotFoundException>(async () =>
                    await _service.UpdateUserDetailsAsync(userDetails));
            repoMock.Verify(r => r.UpdateUserAsync(It.IsAny<User>()), Times.Once());
        }

    }
}
