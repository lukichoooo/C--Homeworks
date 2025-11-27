using Core.Dtos;
using Core.Interfaces;
using Core.Enums;
using Presentation.Controllers;
using Moq;
using Microsoft.AspNetCore.Mvc;
using Core.Exceptions.LoanExceptions;
using Core.Entities;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;

namespace Tests.Presentation
{
    [TestFixture]
    public class LoanControllerTests
    {
        private LoanController _controller;

        private LoanController CreateController(ILoanService mock)
            => new(mock);

        private LoanDto CreateDto(int id, int userId = 10)
            => new()
            {
                Id = id,
                LoanTime = DateTime.UnixEpoch,
                Period = TimeSpan.Zero,
                Amount = 100,
                Currency = CurrencyType.GEL,
                Status = LoanStatus.Approved,
                Type = LoanType.Auto,
                UserId = userId
            };

        [TestCase(1)]
        public async Task GetLoanByIdAsync_Success(int id)
        {
            LoanDto dto = CreateDto(id);
            var mock = new Mock<ILoanService>();
            mock.Setup(s => s.GetLoanByIdAsync(id))
                .ReturnsAsync(dto);
            _controller = CreateController(mock.Object);

            var res = await _controller.GetLoanByIdAsync(id) as OkObjectResult;

            Assert.That(res, Is.Not.Null);
            Assert.That(res.StatusCode, Is.EqualTo(200));
            Assert.That(((LoanDto)res.Value).Id, Is.EqualTo(id));
            mock.Verify(s => s.GetLoanByIdAsync(id), Times.Once());
        }


        [TestCase(1)]
        public async Task GetLoanByIdAsync_NotFount_Throws(int id)
        {
            LoanDto dto = CreateDto(id);
            var mock = new Mock<ILoanService>();
            mock.Setup(s => s.GetLoanByIdAsync(id))
                .ThrowsAsync(new LoanNotFoundException());
            _controller = CreateController(mock.Object);

            Assert.ThrowsAsync<LoanNotFoundException>(async () =>
                    await _controller.GetLoanByIdAsync(id));
            mock.Verify(s => s.GetLoanByIdAsync(id), Times.Once());
        }


        [TestCase(1)]
        public async Task UpdateLoanAsync_Success(int id)
        {
            LoanDto dto = CreateDto(id);
            var mock = new Mock<ILoanService>();
            mock.Setup(s => s.UpdateLoanAsync(dto))
                .ReturnsAsync(dto);
            _controller = CreateController(mock.Object);

            var res = await _controller.UpdateLoanAsync(dto) as OkObjectResult;

            Assert.That(res, Is.Not.Null);
            Assert.That(res.StatusCode, Is.EqualTo(200));
            Assert.That(((LoanDto)res.Value).Id, Is.EqualTo(id));
            mock.Verify(s => s.UpdateLoanAsync(dto), Times.Once());
        }


        [TestCase(1)]
        public async Task UpdateLoanDtoAsync_NotFound_Throws(int id)
        {
            LoanDto dto = CreateDto(id);
            var mock = new Mock<ILoanService>();
            mock.Setup(s => s.UpdateLoanAsync(dto))
                .ThrowsAsync(new LoanNotFoundException());
            _controller = CreateController(mock.Object);

            Assert.ThrowsAsync<LoanNotFoundException>(async () =>
                    await _controller.UpdateLoanAsync(dto));
            mock.Verify(s => s.UpdateLoanAsync(dto), Times.Once());
        }


        [TestCase(new int[] { })]
        [TestCase(new[] { 1, 2, 3, 4, 5 })]
        public async Task GetAllLoansByUserIdAsync_Success(int[] loanIds)
        {
            const int userId = 5;
            List<LoanDto> loans = loanIds.Select(id => CreateDto(id, userId)).ToList();
            var mock = new Mock<ILoanService>();
            mock.Setup(s => s.GetAllLoansByUserIdAsync(userId))
                .ReturnsAsync(loans);
            _controller = CreateController(mock.Object);

            var res = await _controller.GetAllLoansByUserIdAsync(userId) as OkObjectResult;

            Assert.That(res, Is.Not.Null);
            Assert.That(res.StatusCode, Is.EqualTo(200));
            Assert.That(((List<LoanDto>)res.Value).OrderBy(l => l.Id),
                    Is.EquivalentTo(loans.OrderBy(l => l.Id)));
            mock.Verify(s => s.GetAllLoansByUserIdAsync(userId), Times.Once());
        }


        [Test]
        public async Task CreateLoanAsync_SetsUserIdAndCallsService()
        {
            // Arrange
            const int userId = 42;
            var loanDto = new LoanDto
            {
                Id = 1,
                LoanTime = DateTime.UtcNow,
                Period = TimeSpan.FromDays(30),
                Amount = 1000,
                Currency = CurrencyType.USD,
                Status = LoanStatus.Pending,
                Type = LoanType.Fast,
                UserId = 0 // will be overridden
            };

            var serviceMock = new Mock<ILoanService>();
            serviceMock
                .Setup(s => s.CreateLoanAsync(It.IsAny<LoanDto>()))
                .ReturnsAsync((LoanDto dto) => dto); // just echo back

            var controller = new LoanController(serviceMock.Object);

            // Mock HttpContext and User
            var claims = new List<Claim> { new("Id", userId.ToString()) };
            var identity = new ClaimsIdentity(claims, "TestAuthType");
            var user = new ClaimsPrincipal(identity);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };

            // Act
            var result = await controller.CreateLoanAsync(loanDto) as OkObjectResult;

            // Assert
            Assert.That(result, Is.Not.Null);
            var returnedDto = result.Value as LoanDto;
            Assert.That(returnedDto, Is.Not.Null);
            Assert.That(userId, Is.EqualTo(returnedDto!.UserId));

            serviceMock.Verify(s => s.CreateLoanAsync(It.Is<LoanDto>(d => d.UserId == userId)), Times.Once);
        }

    }
}
