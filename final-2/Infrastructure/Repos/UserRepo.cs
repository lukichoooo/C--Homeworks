
using Core.Entities;
using Core.Enums;
using Core.Exceptions.UserExceptions;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repos
{
    public class UserRepo(BankContext context) : IUserRepo
    {
        private readonly BankContext _context = context;

        public async Task<User> AddUserAsync(User user)
        {
            if (await _context.Users.FirstOrDefaultAsync(u => u.Email == user.Email) is not null)
                throw new UserAlreadyExistsException(user.Email);
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User> DeleteUserByEmailAsync(string email)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user is null)
                throw new UserNotFoundException(email);
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
            => await _context.Users.ToListAsync();

        public async Task<User?> GetUserByEmailAsync(string email)
            => await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

        public async Task<User?> GetUserByIdAsync(int id)
            => await _context.Users.FirstOrDefaultAsync(u => u.Id == id);


        public async Task<User> UpdateUserAsync(User updated)
        {
            var onDbUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == updated.Id);
            if (onDbUser is null)
                throw new UserNotFoundException($"user not found ID={updated.Id}");

            onDbUser.FirstName = updated.FirstName;
            onDbUser.LastName = updated.LastName;
            onDbUser.UserName = updated.UserName;
            onDbUser.Email = updated.Email;
            onDbUser.Salary = updated.Salary;
            onDbUser.IsBlocked = updated.IsBlocked;

            await _context.SaveChangesAsync();
            return onDbUser;
        }

        public async Task<IEnumerable<User>> GetFilteredUsers(RoleType? role = null, bool? isBlocked = null, decimal? minSalary = null, decimal? maxSalary = null, string userName = null, DateTime? minBirthDate = null, DateTime? maxBirthDate = null)
        {
            throw new NotImplementedException();
            // TODO
        }

    }
}
