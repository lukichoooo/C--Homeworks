using Core.Dtos;
using Core.Entities;

namespace Core.Interfaces
{
    public interface ILoanService
    {
        public Task<LoanDto> GetLoanByIdAsync(int id);
        public Task<LoanDto> UpdateLoanAsync(LoanDto dto);
        public Task<List<LoanDto>> GetAllLoansByUserIdAsync(int userId);
        public Task<LoanDto> CreateLoanAsync(LoanDto dto);
    }
}
