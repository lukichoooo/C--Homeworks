using Core.Dtos;
using Core.Entities;
using Core.Interfaces;
using Infrastructure.Services;

namespace Tests.Infrastructure
{
    [TestFixture]
    public class UserMapperTests
    {
        private IUserMapper _mapper;

        [OneTimeSetUp]
        public void BeforeAll()
        {
            _mapper = new UserMapper();
        }


        [TestCase("Lukacho", "useremail@example.com", "epicPassy23")]
        [TestCase("Giviko", "givi22@example.com", "o_aasfafafs")]
        [TestCase("personaplaya", "dundun@example.com", "asfdasjwk1")]
        public void ToUser_From_LoginRequest(
                string userName,
                string email,
                string password
                )
        {
            var login = new LoginRequest(userName, email, password);

            var res = _mapper.ToUser(login);

            Assert.That(res, Is.Not.Null);
            foreach (var prop in typeof(LoginRequest).GetProperties())
            {
                var expected = prop.GetValue(login);
                var actual = typeof(User).GetProperty(prop.Name)!.GetValue(res);
                Assert.That(actual, Is.EqualTo(expected));
            }
        }


        [TestCase("Luka", "Lasnameo", "usranom", "Luk@exampl.com", "2003-05-17", 2003.5, "epicpassCantGuess22")]
        [TestCase("asdda", "aaauuuaa", "usranom", "aoooou@exampl.com", "2001-05-17", 2003.5, "epicpassCantGuess22")]
        [TestCase("TestUser", "Lasnameo", "usranom", "Luk@exampl.com", "2003-01-17", 0.5, "epicpassCantGuess22")]
        public void ToUser_From_RegisterRequest(
            string firstName,
            string lastName,
            string userName,
            string email,
            string birthDateString,
            decimal salary,
            string password)
        {
            var register = new RegisterRequest(
                firstName,
                lastName,
                userName,
                email,
                DateTime.Parse(birthDateString),
                salary,
                password
                    );

            var res = _mapper.ToUser(register);

            Assert.That(res, Is.Not.Null);
            foreach (var prop in typeof(RegisterRequest).GetProperties())
            {
                var expected = prop.GetValue(register);
                var actual = typeof(User).GetProperty(prop.Name)!.GetValue(res);
                Assert.That(actual, Is.EqualTo(expected));
            }
        }


        [TestCase(1, "Luka", "Lasnameo", "usranom", "Luk@exampl.com", "2003-05-17", false, 2003.5)]
        [TestCase(2, "asdda", "aaauuuaa", "usranom", "aoooou@exampl.com", "2001-05-17", true, 150.25)]
        [TestCase(3, "TestUser", "Lasnameo", "usranom", "Luk@exampl.com", "2003-01-17", false, 0.5)]
        public void ToUser_From_UserDetails(
                    int id,
                    string firstName,
                    string lastName,
                    string userName,
                    string email,
                    DateTime birthDate,
                    bool isBlocked,
                    decimal salary)
        {
            var register = new UserDetails(
                Id: id,
                FirstName: firstName,
                LastName: lastName,
                UserName: userName,
                Email: email,
                BirthDate: birthDate,
                IsBlocked: isBlocked,
                Salary: salary
                    );

            var res = _mapper.ToUser(register);

            Assert.That(res, Is.Not.Null);
            foreach (var prop in typeof(UserDetails).GetProperties())
            {
                var expected = prop.GetValue(register);
                var actual = typeof(User).GetProperty(prop.Name)!.GetValue(res);
                Assert.That(actual, Is.EqualTo(expected));
            }
        }


        [TestCase("Luka", "Lasnameo", "usranom", "Luk@exampl.com", "2003-05-17", 2003.5)]
        [TestCase("asdda", "aaauuuaa", "usranom", "aoooou@exampl.com", "2001-05-17", 2003.5)]
        [TestCase("TestUser", "Lasnameo", "usranom", "Luk@exampl.com", "2003-01-17", 0.5)]
        public void ToUserDetails_From_User(
            string firstName,
            string lastName,
            string userName,
            string email,
            DateTime birthDate,
            decimal salary)
        {
            var user = new User
            {
                FirstName = firstName,
                LastName = lastName,
                UserName = userName,
                Email = email,
                BirthDate = birthDate,
                Salary = salary
            };

            var res = _mapper.ToUserDetails(user);


            Assert.That(res, Is.Not.Null);
            foreach (var prop in typeof(UserDetails).GetProperties())
            {
                var expected = typeof(User).GetProperty(prop.Name)!.GetValue(user);
                var actual = prop.GetValue(res);
                Assert.That(actual, Is.EqualTo(expected));
            }
        }

        [TestCase(1, "asdao", "LD")]
        [TestCase(2, "ossawa", "MA")]
        [TestCase(3, "watashi", "KD")]
        public void ToUserDto_From_User(
                int id,
                string userName,
                string initials
                )
        {
            var user = new User
            {
                Id = id,
                FirstName = $"{initials[0]}bleh",
                LastName = $"{initials[1]}bleaah",
                UserName = userName
            };

            var res = _mapper.ToUserDto(user);

            Assert.That(res, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(res.Id, Is.EqualTo(user.Id));
                Assert.That(res.UserName, Is.EqualTo(user.UserName));
                Assert.That(res.Initials[0], Is.EqualTo(user.FirstName[0]));
                Assert.That(res.Initials[1], Is.EqualTo(user.LastName[0]));
            });

        }
    }
}
