using Core.Entities;

namespace Core.Interfaces
{
    public interface IUserContextProvider
    {
        public User GetCurrentUser();
    }
}
