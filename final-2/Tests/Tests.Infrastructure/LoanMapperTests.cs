using Core.Dtos;
using Core.Entities;
using Core.Enums;
using Core.Interfaces;
using Infrastructure.Services;

namespace Tests.Infrastructure
{
    [TestFixture]
    public class LoanMapperTests
    {
        private ILoanMapper _mapper;

        [SetUp]
        public void Setup()
        {
            _mapper = new LoanMapper();
        }

        [Test]
        public void ToLoan_From_Dto_SimpleTest()
        {
            var dto = new LoanDto
            {
                Id = 1,
                LoanTime = DateTime.UnixEpoch,
                Period = TimeSpan.FromDays(30),
                Amount = 10000m,
                Currency = CurrencyType.GEL,
                Status = LoanStatus.Rejected,
                Type = LoanType.Auto,
                UserId = 1
            };

            var loan = _mapper.ToLoan(dto);

            Assert.Multiple(() =>
            {
                Assert.That(loan.Id, Is.EqualTo(dto.Id));
                Assert.That(loan.LoanTime, Is.EqualTo(dto.LoanTime));
                Assert.That(loan.Period, Is.EqualTo(dto.Period));
                Assert.That(loan.Amount, Is.EqualTo(dto.Amount));
                Assert.That(loan.Currency, Is.EqualTo(dto.Currency));
                Assert.That(loan.Status, Is.EqualTo(dto.Status));
                Assert.That(loan.Type, Is.EqualTo(dto.Type));
                Assert.That(loan.UserId, Is.EqualTo(dto.UserId));
            });
        }

        [Test]
        public void ToLoanDto_From_Loan_SimpleTest()
        {
            // Arrange
            var loan = new Loan
            {
                Id = 1,
                LoanTime = DateTime.UnixEpoch,
                Period = TimeSpan.FromDays(30),
                Amount = 10000m,
                Currency = CurrencyType.GEL,
                Status = LoanStatus.Rejected,
                Type = LoanType.Auto,
                User = new User(),
                UserId = 1
            };

            // Act
            var dto = _mapper.ToLoanDto(loan);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(dto.Id, Is.EqualTo(loan.Id));
                Assert.That(dto.LoanTime, Is.EqualTo(loan.LoanTime));
                Assert.That(dto.Period, Is.EqualTo(loan.Period));
                Assert.That(dto.Amount, Is.EqualTo(loan.Amount));
                Assert.That(dto.Currency, Is.EqualTo(loan.Currency));
                Assert.That(dto.Status, Is.EqualTo(loan.Status));
                Assert.That(dto.Type, Is.EqualTo(loan.Type));
                Assert.That(dto.UserId, Is.EqualTo(loan.UserId));
            });
        }
    }
}
