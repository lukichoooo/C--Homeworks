using Core.Dtos;
using Core.Entities;
using Core.Exceptions.UserExceptions;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Moq;
using Presentation.Controllers;

namespace Tests.Presentation
{
    [TestFixture]
    public class UserControllerTests
    {
        private UserController _controller;


        private UserDetails CreateUserDetails(int id)
            => new(
                id,
                "hallo",
                "hallo",
                "hallo",
                "hallo",
                DateTime.UnixEpoch,
                false,
                1000
                  );

        [TestCase(1)]
        public async Task GetUserByIdAsync_Success(int id)
        {
            var userDetails = CreateUserDetails(id);
            var mock = new Mock<IUserService>();
            mock.Setup(s => s.GetUserByIdAsync(id))
                .ReturnsAsync(userDetails);
            _controller = new UserController(mock.Object);

            ObjectResult res = (ObjectResult)await _controller.GetUserByIdAsync(id);

            Assert.That(res, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(res.StatusCode, Is.EqualTo(200));
                Assert.That(res.Value, Is.EqualTo(userDetails));
            });
            mock.Verify(s => s.GetUserByIdAsync(id), Times.Once());
        }



        [TestCase(1)]
        public async Task GetUserByIdAsync_Throws(int id)
        {
            var mock = new Mock<IUserService>();
            mock.Setup(s => s.GetUserByIdAsync(id))
                .ThrowsAsync(new UserNotFoundException());
            _controller = new UserController(mock.Object);

            Assert.ThrowsAsync<UserNotFoundException>(async () =>
                    await _controller.GetUserByIdAsync(id));
            mock.Verify(s => s.GetUserByIdAsync(id), Times.Once());
        }



        [TestCase(new[] { 1, 2, 3, 4 })]
        [TestCase(new int[] { })]
        public async Task GetAllUsers_Success(int[] ids)
        {
            var userDtos = ids.Select(id => new UserDto(id, "name", "LastAN")).ToList();
            var mock = new Mock<IUserService>();
            mock.Setup(s => s.GetAllUsersAsync())
                .ReturnsAsync(userDtos);
            _controller = new UserController(mock.Object);

            var res = await _controller.GetAllUsersAsync() as OkObjectResult;

            Assert.That(res, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(res.Value, Is.Not.Null);
                Assert.That((res.Value as IEnumerable<UserDto>).Select(u => u.Id).Order(),
                        Is.EquivalentTo(ids.Order()));
            });
            mock.Verify(s => s.GetAllUsersAsync(), Times.Once());
        }


        [TestCase(1)]
        public async Task UpdateUserAsync_Success(int id)
        {
            var details = CreateUserDetails(id);
            var mock = new Mock<IUserService>();
            mock.Setup(s => s.UpdateUserDetailsAsync(details))
                .ReturnsAsync(details);
            _controller = new UserController(mock.Object);

            var res = await _controller.UpdateUserAsync(details) as OkObjectResult;

            Assert.That(res, Is.Not.Null);
            Assert.That(res.StatusCode, Is.EqualTo(200));
            Assert.That(res.Value, Is.EqualTo(details));
            mock.Verify(s => s.UpdateUserDetailsAsync(details), Times.Once());
        }



        [TestCase(1)]
        public async Task UpdateUserAsync_NotFound_Throws(int id)
        {
            var details = CreateUserDetails(id);
            var mock = new Mock<IUserService>();
            mock.Setup(s => s.UpdateUserDetailsAsync(details))
                .ThrowsAsync(new UserNotFoundException());
            _controller = new UserController(mock.Object);

            Assert.ThrowsAsync<UserNotFoundException>(async () =>
                    await _controller.UpdateUserAsync(details));
            mock.Verify(s => s.UpdateUserDetailsAsync(details), Times.Once());
        }


        [TestCase(1)]
        public async Task DeleteUserByEmailAsync_Success(int id)
        {
            var details = CreateUserDetails(id);
            var mock = new Mock<IUserService>();
            mock.Setup(s => s.DeleteUserByEmailAsync(details.Email))
                .ReturnsAsync(details);
            _controller = new UserController(mock.Object);

            var res = await _controller.DeleteUserByEmailAsync(details.Email) as OkObjectResult;

            Assert.That(res, Is.Not.Null);
            Assert.That(res.Value, Is.EqualTo(details));
            mock.Verify(s => s.DeleteUserByEmailAsync(details.Email), Times.Once());
        }


        [TestCase(1)]
        public async Task DeleteUserByEmailAsync_NotFound_Fail(int id)
        {
            var details = CreateUserDetails(id);
            var mock = new Mock<IUserService>();
            mock.Setup(s => s.DeleteUserByEmailAsync(details.Email))
                .ThrowsAsync(new UserNotFoundException());
            _controller = new UserController(mock.Object);

            Assert.ThrowsAsync<UserNotFoundException>(async () =>
                    await _controller.DeleteUserByEmailAsync(details.Email));
            mock.Verify(s => s.DeleteUserByEmailAsync(details.Email), Times.Once());
        }

    }
}
