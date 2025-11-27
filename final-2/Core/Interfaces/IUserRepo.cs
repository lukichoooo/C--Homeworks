using Core.Entities;
using Core.Enums;

namespace Core.Interfaces
{
    public interface IUserRepo
    {
        public Task<User?> GetUserByIdAsync(int id);
        public Task<User?> GetUserByEmailAsync(string email);
        public Task<IEnumerable<User>> GetAllUsersAsync();

        public Task<User> AddUserAsync(User user);
        public Task<User> UpdateUserAsync(User user);
        public Task<User> DeleteUserByEmailAsync(string email);

        public Task<IEnumerable<User>> GetFilteredUsers(
                RoleType? role = null,
                bool? isBlocked = null,
                decimal? minSalary = null,
                decimal? maxSalary = null,
                string userName = null,
                DateTime? minBirthDate = null,
                DateTime? maxBirthDate = null
            );
    }
}
