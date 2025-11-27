using Core.Dtos;
using Core.Entities;

namespace Core.Interfaces
{
    public interface ILoanMapper
    {
        public Loan ToLoan(LoanDto dto);
        public LoanDto ToLoanDto(Loan loan);
    }
}
