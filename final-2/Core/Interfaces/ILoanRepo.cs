using Core.Entities;
using Core.Enums;

namespace Core.Interfaces
{
    public interface ILoanRepo
    {
        public Task<List<Loan>> GetAllLoansByUserIdAsync(int userId);
        public Task<List<Loan>> GetAllLoansByStatusAsync(LoanStatus status);
        public Task<Loan> UpdateLoanAsync(Loan updated);
        public Task<Loan?> GetLoanByIdAsync(int id);
        public Task<Loan> CreateLoanAsync(Loan loan);
    }
}
