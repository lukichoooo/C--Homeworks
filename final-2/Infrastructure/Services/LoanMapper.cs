
using Core.Dtos;
using Core.Entities;
using Core.Interfaces;

namespace Infrastructure.Services
{
    public class LoanMapper : ILoanMapper
    {
        public Loan ToLoan(LoanDto dto)
            => new()
            {
                Id = dto.Id,
                LoanTime = dto.LoanTime,
                Period = dto.Period,
                Amount = dto.Amount,
                Currency = dto.Currency,
                Status = dto.Status,
                Type = dto.Type,
                UserId = dto.UserId,
            };

        public LoanDto ToLoanDto(Loan loan)
            => new(
                loan.Id,
                loan.LoanTime,
                loan.Period,
                loan.Amount,
                loan.Currency,
                loan.Status,
                loan.Type,
                loan.UserId
            );
    }
}

