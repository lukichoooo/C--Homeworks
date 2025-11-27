using System.Runtime.CompilerServices;
using Core.Dtos;
using Core.Entities;
using Core.Enums;
using Core.Exceptions.LoanExceptions;
using Core.Exceptions.UserExceptions;
using Core.Interfaces;

namespace Infrastructure.Services
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepo _repo;
        private readonly ILoanMapper _mapper;
        private readonly IUserRepo _userRepo;

        public LoanService(ILoanRepo repo, ILoanMapper mapper, IUserRepo userRepo)
        {
            _repo = repo;
            _mapper = mapper;
            _userRepo = userRepo;
        }

        public async Task<LoanDto> CreateLoanAsync(LoanDto dto)
        {
            dto.Status = LoanStatus.Pending;
            User user = await _userRepo.GetUserByIdAsync(dto.UserId);
            if (user.IsBlocked)
                throw new UserIsBlockedException($"User with ID={dto.UserId} is Blocked");

            return _mapper.ToLoanDto(await _repo.CreateLoanAsync(_mapper.ToLoan(dto)));
        }

        public async Task<List<LoanDto>> GetAllLoansByUserIdAsync(int userId)
            => (await _repo.GetAllLoansByUserIdAsync(userId))
                    .Select(_mapper.ToLoanDto)
                    .ToList();

        public async Task<LoanDto> GetLoanByIdAsync(int id)
        {
            Loan? loan = await _repo.GetLoanByIdAsync(id);
            if (loan is null)
                throw new LoanNotFoundException($"Loan Not Found With ID={id}");
            return _mapper.ToLoanDto(loan);
        }

        public async Task<LoanDto> UpdateLoanAsync(LoanDto dto)
            => _mapper.ToLoanDto(await _repo.UpdateLoanAsync(_mapper.ToLoan(dto)));

    }
}
