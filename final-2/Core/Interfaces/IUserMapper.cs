using Core.Dtos;
using Core.Entities;

namespace Core.Interfaces
{
    public interface IUserMapper
    {
        public User ToUser(LoginRequest login);
        public User ToUser(RegisterRequest register);
        public User ToUser(UserDetails details);
        public UserDetails ToUserDetails(User user);
        public UserDto ToUserDto(User user);
    }
}
