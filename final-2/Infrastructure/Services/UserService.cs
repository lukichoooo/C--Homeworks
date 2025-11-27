using Core.Dtos;
using Core.Entities;
using Core.Enums;
using Core.Exceptions.UserExceptions;
using Core.Interfaces;

namespace Infrastructure.Services
{
    public class UserService(IUserRepo repo, IUserMapper mapper) : IUserService
    {
        private readonly IUserRepo _repo = repo;
        private readonly IUserMapper _mapper = mapper;

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
            => (await _repo.GetAllUsersAsync()).Select(_mapper.ToUserDto);

        public async Task<UserDetails> AddUserAsync(RegisterRequest registerRequest)
            => _mapper.ToUserDetails(await _repo.AddUserAsync(_mapper.ToUser(registerRequest)));

        public async Task<UserDetails> DeleteUserByEmailAsync(string email)
            => _mapper.ToUserDetails(await _repo.DeleteUserByEmailAsync(email));

        public async Task<UserDetails> GetUserByIdAsync(int id)
        {
            var user = await _repo.GetUserByIdAsync(id);
            if (user is null)
                throw new UserNotFoundException($"User not found with ID = {id}");
            return _mapper.ToUserDetails(user);
        }

        public async Task<UserDetails> UpdateUserDetailsAsync(UserDetails userDetails)
            => _mapper.ToUserDetails(await _repo.UpdateUserAsync(_mapper.ToUser(userDetails)));

        public Task<IEnumerable<User>> GetFilteredUsers(RoleType? role = null, bool? isBlocked = null, decimal? minSalary = null, decimal? maxSalary = null, string? userName = null, DateTime? minBirthDate = null, DateTime? maxBirthDate = null)
        {
            throw new NotImplementedException();
        }


    }
}
