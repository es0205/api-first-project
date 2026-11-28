using Entities;

namespace Services
{
    public interface IUsersService
    {
        Task AddUser(User user);
        Task<User> GetUser(UserLog logInUser);
        Task UpdateUser(int id, User updateUserDetails);
    }
}