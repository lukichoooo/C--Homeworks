using Core.Entities;
using Core.Enums;
using Core.Exceptions.LoanExceptions;
using Core.Interfaces;
using Infrastructure.Repos;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace Tests.Infrastructure
{
    [TestFixture]
    public class LoanRepoTests
    {
        private ILoanRepo _repo;
        private BankContext _context;

        [OneTimeSetUp]
        public void BeforeAll()
        {
            var options = new DbContextOptionsBuilder<BankContext>()
                .UseInMemoryDatabase("brah")
                .Options;

            _context = new BankContext(options);
            _repo = new LoanRepo(_context);
        }

        [SetUp]
        public async Task BeforeEach()
        {
            _context.Loans.RemoveRange(_context.Loans);
            await _context.SaveChangesAsync();
        }

        [OneTimeTearDown]
        public async Task AfterAll()
        {
            await _context.DisposeAsync();
        }

        private static readonly User _user = new User();

        private static Loan CreateLoan(
                int id,
                LoanStatus status = LoanStatus.Approved,
                int userId = 1)
            => new Loan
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


        [TestCase(2, new[] { 1, 2, 3, 4 })]
        [TestCase(1, new int[] { })]
        public async Task GetAllLoansByUserId_Success(int userId, int[] loanIds)
        {
            await _context.Loans.AddRangeAsync(loanIds.Select(id =>
                        CreateLoan(id, LoanStatus.Approved, userId)));
            // other users
            await _context.Loans.AddRangeAsync(loanIds.Select(id =>
                        CreateLoan(id * 20, LoanStatus.Approved, userId * 20)));
            await _context.SaveChangesAsync();

            List<Loan> expected = await _context.Loans.Where(l => l.UserId == userId)
                .ToListAsync();

            List<Loan> res = await _repo.GetAllLoansByUserIdAsync(userId);

            Assert.That(res, Is.Not.Null);
            Assert.That(res.Select(l => l.UserId).Order(),
                    Is.EqualTo(expected.Order()));
        }

        [TestCase(LoanStatus.Approved, new[] { 1, 2, 3, 4 })]
        [TestCase(LoanStatus.Pending, new[] { 2, 3, 4 })]
        [TestCase(LoanStatus.Rejected, new int[] { })]
        public async Task GetAllLoansByStatus(LoanStatus status, int[] loanIds)
        {
            await _context.Loans.AddRangeAsync(loanIds.Select(id =>
                    CreateLoan(id, status)));
            // other status
            await _context.Loans.AddRangeAsync(loanIds.Select(id =>
                    CreateLoan(id * 20, LoanStatus.Approved)));
            await _context.Loans.AddRangeAsync(loanIds.Select(id =>
                    CreateLoan(id * 201, LoanStatus.Rejected)));
            await _context.SaveChangesAsync();

            List<Loan> expected = await _context.Loans.Where(l =>
                    l.Status == status).ToListAsync();

            List<Loan> res = await _repo.GetAllLoansByStatusAsync(status);

            Assert.That(res, Is.Not.Null);
            Assert.That(res.Select(l => l.Status).Order(),
                    Is.EquivalentTo(expected.Select(l => l.Status).Order()));
        }


        [TestCase(1, LoanStatus.Approved, LoanStatus.Rejected)]
        [TestCase(1, LoanStatus.Rejected, LoanStatus.Pending)]
        public async Task UpdateLoanAsync_Success(int id, LoanStatus oldStatus, LoanStatus newSatus)
        {
            Loan oldLoan = CreateLoan(id, oldStatus);
            Loan newLoan = CreateLoan(id, newSatus);
            await _context.Loans.AddAsync(oldLoan);
            await _context.SaveChangesAsync();

            var res = await _repo.UpdateLoanAsync(newLoan);

            Assert.That(res, Is.Not.Null);
            Assert.That(res.Status, Is.EqualTo(newLoan.Status));
        }


        [Test]
        public async Task UpdateLoanAsync_NotFound_Throws()
        {
            Loan newLoan = CreateLoan(1);
            Assert.ThrowsAsync<LoanNotFoundException>(() =>
                    _repo.UpdateLoanAsync(newLoan));
        }


        [TestCase(1)]
        public async Task GetLoanById_Success(int id)
        {
            Loan loan = CreateLoan(id);
            await _context.Loans.AddAsync(loan);
            await _context.SaveChangesAsync();

            var res = await _repo.GetLoanByIdAsync(id);

            Assert.That(res, Is.Not.Null);
            Assert.That(res, Is.EqualTo(loan));
        }

        [Test]
        public async Task GetLoanById_NotFound_Null()
        {
            const int id = 1;
            var res = await _repo.GetLoanByIdAsync(id);
            Assert.That(res, Is.Null);
        }

        [TestCase(1, LoanStatus.Approved)]
        [TestCase(1, LoanStatus.Rejected)]
        public async Task CreateLoanAsync_Success(int id, LoanStatus status)
        {
            Loan loan = CreateLoan(id, status);

            var res = await _repo.CreateLoanAsync(loan);
            var val = await _context.Loans.FirstOrDefaultAsync(l => l.Id == loan.Id);

            Assert.That(res, Is.Not.Null);
            Assert.That(res.Status, Is.EqualTo(loan.Status));
            Assert.That(res, Is.EqualTo(val));
        }
    }

}
