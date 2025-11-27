using Core.Entities;
using Core.Enums;
using Core.Exceptions.LoanExceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repos
{
    public class LoanRepo : ILoanRepo
    {
        private readonly BankContext _context;

        public LoanRepo(BankContext context)
        {
            _context = context;
        }

        public async Task<List<Loan>> GetAllLoansByUserIdAsync(int userId)
            => await _context.Loans
            .Where(l => l.UserId == userId)
            .ToListAsync();

        public async Task<List<Loan>> GetAllLoansByStatusAsync(LoanStatus status)
            => await _context.Loans
            .Where(l => l.Status == status)
            .ToListAsync();

        public async Task<Loan> UpdateLoanAsync(Loan updated)
        {
            var onDbLoan = _context.Loans.FirstOrDefault(l => l.Id == updated.Id);
            if (onDbLoan is null)
                throw new LoanNotFoundException($"Loan not found with ID={updated.Id}");

            onDbLoan.Status = updated.Status;
            onDbLoan.Period = updated.Period;

            await _context.SaveChangesAsync();
            return onDbLoan;
        }

        public async Task<Loan?> GetLoanByIdAsync(int id)
            => await _context.Loans.FirstOrDefaultAsync(l => l.Id == id);

        public async Task<Loan> CreateLoanAsync(Loan loan)
        {
            await _context.Loans.AddAsync(loan);
            await _context.SaveChangesAsync();
            return loan;
        }
    }
}
