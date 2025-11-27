
using Core.Dtos;
using Core.Entities;
using Core.Enums;
using Core.Exceptions.LoanExceptions;
using Core.Interfaces;
using Infrastructure.Services;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tests.Infrastructure
{
    [TestFixture]
    public class LoanServiceTests
    {
        private readonly ILoanMapper _mapper = new LoanMapper();
        private ILoanService _service;

        private ILoanService GenerateService(ILoanRepo mock, IUserRepo userMock)
            => new LoanService(mock, _mapper, userMock);

        private static readonly User _user = new();

        private static Loan CreateLoan(
                int id,
                LoanStatus status = LoanStatus.Approved,
                int userId = 1)
            => new()
            {
                Id = id,
                LoanTime = DateTime.UnixEpoch,
                Period = TimeSpan.Zero,
                Amount = 1000,
                Currency = CurrencyType.USD,
                Status = status,
                Type = LoanType.Fast,
                UserId = userId,
                User = _user
            };


        [TestCase(1)]
        public async Task GetLoanByIdAsync_Success(int id)
        {
            var repoMock = new Mock<ILoanRepo>();
            repoMock.Setup(r => r.GetLoanByIdAsync(id))
                .ReturnsAsync(CreateLoan(id));
            _service = GenerateService(repoMock.Object, null);

            var result = await _service.GetLoanByIdAsync(id);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(id));
            repoMock.Verify(r => r.GetLoanByIdAsync(id), Times.Once());
        }


        [TestCase(1)]
        public async Task GetLoanByIdAsync_NotFound_Throws(int id)
        {
            var repoMock = new Mock<ILoanRepo>();
            repoMock.Setup(r => r.GetLoanByIdAsync(id))
                .ReturnsAsync(() => null);
            _service = GenerateService(repoMock.Object, null);

            Assert.ThrowsAsync<LoanNotFoundException>(async () =>
                    await _service.GetLoanByIdAsync(id));
            repoMock.Verify(r => r.GetLoanByIdAsync(id), Times.Once());
        }


        [TestCase(1)]
        public async Task UpdateLoanAsync_Success(int id)
        {
            Loan loan = CreateLoan(1);
            LoanDto dto = _mapper.ToLoanDto(loan);
            var repoMock = new Mock<ILoanRepo>();
            repoMock.Setup(r => r.UpdateLoanAsync(It.IsAny<Loan>()))
                .ReturnsAsync(() => loan);
            _service = GenerateService(repoMock.Object, null);

            var res = await _service.UpdateLoanAsync(dto);

            Assert.That(res, Is.Not.Null);
            Assert.That(res.Id, Is.EqualTo(id));
            repoMock.Verify(r => r.UpdateLoanAsync(It.IsAny<Loan>()), Times.Once());
        }



        [TestCase(1)]
        public async Task UpdateLoanAsync_NotFound_Throws(int id)
        {
            Loan loan = CreateLoan(1);
            LoanDto dto = _mapper.ToLoanDto(loan);
            var repoMock = new Mock<ILoanRepo>();
            repoMock.Setup(r => r.UpdateLoanAsync(It.IsAny<Loan>()))
                .ThrowsAsync(new LoanNotFoundException());
            _service = GenerateService(repoMock.Object, null);

            Assert.ThrowsAsync<LoanNotFoundException>(async () =>
                await _service.UpdateLoanAsync(dto));
            repoMock.Verify(r => r.UpdateLoanAsync(It.IsAny<Loan>()), Times.Once());
        }


        [TestCase(1)]
        public async Task GetAllLoansByUserId_Succes(int userId)
        {
            int loanIdCount = 1;
            List<Loan> loans = Enumerable.Repeat(CreateLoan(loanIdCount++), 5).ToList();
            var repoMock = new Mock<ILoanRepo>();
            repoMock.Setup(r => r.GetAllLoansByUserIdAsync(It.IsAny<int>()))
                .ReturnsAsync(loans);
            _service = GenerateService(repoMock.Object, null);

            List<LoanDto> res = await _service.GetAllLoansByUserIdAsync(userId);

            Assert.That(res, Is.Not.Null);
            Assert.That(res.Select(l => l.UserId).Order(),
                    Is.EquivalentTo(loans.Select(l => l.UserId).Order()));
            repoMock.Verify(r => r.GetAllLoansByUserIdAsync(userId), Times.Once());
        }


        [TestCase(1)]
        public async Task CreateLoanAsync_Success(int id)
        {
            Loan loan = CreateLoan(1);
            LoanDto dto = _mapper.ToLoanDto(loan);
            var repoMock = new Mock<ILoanRepo>();
            repoMock.Setup(r => r.CreateLoanAsync(It.IsAny<Loan>()))
                .ReturnsAsync(() => loan);
            var userRepoMock = new Mock<IUserRepo>();
            userRepoMock.Setup(r => r.GetUserByIdAsync(loan.UserId))
                .ReturnsAsync(new User());
            _service = GenerateService(repoMock.Object, userRepoMock.Object);

            var res = await _service.CreateLoanAsync(dto);

            Assert.That(res, Is.Not.Null);
            Assert.That(res.Id, Is.EqualTo(id));
            repoMock.Verify(r => r.CreateLoanAsync(It.Is<Loan>(l => l.Id == loan.Id)), Times.Once());
            userRepoMock.Verify(r => r.GetUserByIdAsync(loan.UserId), Times.Once());
        }


    }
}

