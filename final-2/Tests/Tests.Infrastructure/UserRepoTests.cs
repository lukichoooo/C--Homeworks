using System.ComponentModel.DataAnnotations;
using Core.Entities;
using Core.Enums;
using Core.Exceptions.UserExceptions;
using Core.Interfaces;
using Infrastructure.Services;
using Infrastructure.Repos;
using Microsoft.EntityFrameworkCore;

namespace Tests.Infrastructure
{
    [TestFixture]
    public class UserRepoTests
    {
        private IUserRepo _repo;
        private BankContext _context;

        private static User CreateUser(
            int id = 1,
            string? userName = null,
            string? email = null,
            bool isBlocked = false
        )
        {
            return new User
            {
                Id = id,
                FirstName = "brah",
                LastName = "brihhhaa",
                UserName = userName ?? "DefaultUser",
                Email = email ?? "default@example.com",
                BirthDate = DateTime.UnixEpoch,
                Salary = 0m,
                Role = RoleType.User,
                IsBlocked = isBlocked,
                Password = "1234",
            };
        }

        [OneTimeSetUp]
        public void BeforeAll()
        {
            var options = new DbContextOptionsBuilder<BankContext>()
                .UseInMemoryDatabase("TestDb")
                .Options;

            _context = new BankContext(options);
            _repo = new UserRepo(_context);
        }

        [OneTimeTearDown]
        public async Task DisposeAll()
        {
            await _context.DisposeAsync();
        }

        [SetUp]
        public async Task BeforeEach()
        {
            await _context.Database.EnsureCreatedAsync();

            _context.Users.RemoveRange(_context.Users);
            _context.Loans.RemoveRange(_context.Loans);

            await _context.SaveChangesAsync();
        }

        [TestCase(1)]
        public async Task GetUserByIdAsync_Exists_Success(int id)
        {
            var user = CreateUser(id);
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            var res = await _repo.GetUserByIdAsync(id);

            Assert.That(res, Is.Not.Null);
            Assert.That(res.Id, Is.EqualTo(user.Id));
        }

        [TestCase(1)]
        public async Task GetUserByIdAsync_NotFound_Fail(int id)
        {
            var res = await _repo.GetUserByIdAsync(id);

            Assert.That(res, Is.Null);
        }


        [TestCase("luka@exampl.com")]
        public async Task GetUserByEmailAsync_Exists_Success(string email)
        {
            var user = CreateUser(email: email);
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            var res = await _repo.GetUserByEmailAsync(email);

            Assert.That(res, Is.Not.Null);
            Assert.That(res.Email, Is.EqualTo(user.Email));
        }


        [TestCase("luka@exampl.com")]
        public async Task GetUserByEmailAsync_NotFound_Fail(string email)
        {
            var res = await _repo.GetUserByEmailAsync(email);

            Assert.That(res, Is.Null);
        }


        [TestCase(new[] { 1, 2, 4 })]
        public async Task GetAllUsersAsync_Contains_Success(int[] ids)
        {
            var users = ids.Select(id => CreateUser(id));
            foreach (var user in users)
                await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            var res = await _repo.GetAllUsersAsync();

            Assert.That(res, Is.Not.Null);
            Assert.That(res.Select(u => u.Id), Is.EquivalentTo(users.Select(u => u.Id)));
        }


        [Test]
        public async Task GetAllUsersAsync_Empty()
        {
            var res = await _repo.GetAllUsersAsync();

            Assert.That(res, Is.Not.Null);
            Assert.That(res, Is.Empty);
        }


        [TestCase(1)]
        public async Task AddUserAsync_Success_Added(int id)
        {
            var user = CreateUser(id);

            await _repo.AddUserAsync(user);
            User res = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

            Assert.That(res, Is.Not.Null);
            Assert.That(res.Id, Is.EqualTo(user.Id));
        }

        [TestCase(1)]
        public async Task AddUserAsync_Fail_AlreadyExists(int id)
        {
            var user = CreateUser(id);
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            User res = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);

            Assert.ThrowsAsync<UserAlreadyExistsException>(async () => await _repo.AddUserAsync(user));
        }


        [TestCase(
                "UserName", "Email", false,
                "newUserName", "newEmail", true
                )]
        public async Task UpdateUserAsync_Success(
                string userName, string email, bool isBlocked,
                string newUserName, string newEmail, bool newIsBlocked
                )
        {
            const int id = 1;
            var user = CreateUser(
                    id: id,
                    userName: userName,
                    email: email,
                    isBlocked: isBlocked
                    );
            var updatedUser = CreateUser(
                    id: id,
                    userName: newUserName,
                    email: newEmail,
                    isBlocked: newIsBlocked
                    );
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            var rv = await _repo.UpdateUserAsync(updatedUser);
            User res = await _context.Users.FindAsync(id);

            Assert.Multiple(() =>
            {
                Assert.That(rv, Is.Not.Null);
                Assert.That(res, Is.Not.Null);
            });

            Assert.That(res, Is.EqualTo(rv));
            Assert.Multiple(() =>
            {
                Assert.That(res.Id, Is.EqualTo(updatedUser.Id));
                Assert.That(res.Email, Is.EqualTo(updatedUser.Email));
                Assert.That(res.UserName, Is.EqualTo(updatedUser.UserName));
                Assert.That(res.IsBlocked, Is.EqualTo(updatedUser.IsBlocked));
            });

        }




        [TestCase("UserName", "Email", false)]
        public async Task UpdateUserAsync_NotFound_Fail(
                string userName, string email, bool isBlocked
                )
        {
            const int id = 1;
            var user = CreateUser(
                    id: id,
                    userName: userName,
                    email: email,
                    isBlocked: isBlocked
                    );

            Assert.ThrowsAsync<UserNotFoundException>(async ()
                    => await _repo.UpdateUserAsync(user));
        }


        [TestCase("UserName", "Email", false)]
        public async Task UpdateUserAsync_SameObject(
                string userName, string email, bool isBlocked
                )
        {
            const int id = 1;
            var user = CreateUser(
                id: id,
                userName: userName,
                email: email,
                isBlocked: isBlocked
                    );
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            var rv = await _repo.UpdateUserAsync(user);
            User res = await _context.Users.FindAsync(id);

            Assert.Multiple(() =>
            {
                Assert.That(rv, Is.Not.Null);
                Assert.That(res, Is.Not.Null);
            });

            Assert.That(res, Is.EqualTo(rv));
            Assert.Multiple(() =>
            {
                Assert.That(res.Id, Is.EqualTo(user.Id));
                Assert.That(res.Email, Is.EqualTo(user.Email));
                Assert.That(res.UserName, Is.EqualTo(user.UserName));
                Assert.That(res.IsBlocked, Is.EqualTo(user.IsBlocked));
            });

        }


        [TestCase("lukExmpl@gmail.com")]
        public async Task DeleteUserByEmailAsync_Exists_Success(string email)
        {
            var user = CreateUser(email: email);
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            var rv = await _repo.DeleteUserByEmailAsync(user.Email);
            User res = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            Assert.That(rv, Is.Not.Null);
            Assert.That(rv.Email, Is.EqualTo(user.Email));
            Assert.That(res, Is.Null);
        }



        [TestCase("lukExmpl@gmail.com")]
        public async Task DeleteUserByEmailAsync_NotFound_Fail(string email)
        {
            Assert.ThrowsAsync<UserNotFoundException>(async ()
                    => await _repo.DeleteUserByEmailAsync(email)
                    );
        }


        /// uhhhhh GetFilteredUsers ......
    }
}






