using Core.Dtos;
using Core.Entities;
using Core.Interfaces;

namespace Infrastructure.Services
{
    public class UserMapper : IUserMapper
    {
        private static T Convert<F, T>(F from)
        {
            List<string> commonPropNames =
                typeof(F).GetProperties()
                .Select(p => p.Name)
                .Intersect(
                        typeof(T).GetProperties()
                        .Select(p => p.Name)).ToList();

            T res = DummyFactory.CreateDummy<T>();

            foreach (var propName in commonPropNames)
            {
                typeof(T).GetProperty(propName)!.SetValue(res,
                        typeof(F).GetProperty(propName)!.GetValue(from));
            }
            return res;
        }

        public User ToUser(LoginRequest login)
            => new()
            {
                UserName = login.UserName,
                Email = login.Email,
                Password = login.Password
            };

        public User ToUser(RegisterRequest register)
        => new()
        {
            FirstName = register.FirstName,
            LastName = register.LastName,
            UserName = register.UserName,
            Email = register.Email,
            BirthDate = register.BirthDate,
            Salary = register.Salary,
            Password = register.Password,
        };


        public UserDetails ToUserDetails(User user)
            => new(
                    Id: user.Id,
                    FirstName: user.FirstName,
                    LastName: user.LastName,
                    UserName: user.UserName,
                    Email: user.Email,
                    BirthDate: user.BirthDate,
                    IsBlocked: user.IsBlocked,
                    Salary: user.Salary
                );

        public User ToUser(UserDetails details)
        => new()
        {
            Id = details.Id,
            FirstName = details.FirstName,
            LastName = details.LastName,
            UserName = details.UserName,
            Email = details.Email,
            BirthDate = details.BirthDate,
            IsBlocked = details.IsBlocked,
            Salary = details.Salary
        };

        public UserDto ToUserDto(User user)
            => new(
                        Id: user.Id,
                        UserName: user.UserName,
                        Initials: $"{user.FirstName?.FirstOrDefault() ?? '?'}{user.LastName?.FirstOrDefault() ?? '?'}".ToUpper()
                    );
    }
}
