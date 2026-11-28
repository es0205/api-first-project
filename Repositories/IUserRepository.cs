using Entities;

namespace Repositories
{
    public interface IUserRepository
    {
        Task AddUser(User user);
        Task<User> GetUser(UserLog logInUser);
        Task UpdateUser(int id, User updateUserDetails);
    }
}