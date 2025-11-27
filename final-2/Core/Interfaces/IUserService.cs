using Core.Dtos;
using Core.Entities;
using Core.Enums;

namespace Core.Interfaces
{
    public interface IUserService
    {
        public Task<UserDetails> GetUserByIdAsync(int id);
        public Task<IEnumerable<UserDto>> GetAllUsersAsync();
        public Task<UserDetails> AddUserAsync(RegisterRequest registerRequest);
        public Task<UserDetails> UpdateUserDetailsAsync(UserDetails user);
        public Task<UserDetails> DeleteUserByEmailAsync(string email);

        public Task<IEnumerable<User>> GetFilteredUsers(
                RoleType? role = null,
                bool? isBlocked = null,
                decimal? minSalary = null,
                decimal? maxSalary = null,
                string? userName = null,
                DateTime? minBirthDate = null,
                DateTime? maxBirthDate = null
            );
    }
}
