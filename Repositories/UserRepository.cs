using Entities;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ManagementDbContext _mdc;

        public UserRepository(ManagementDbContext mdc)
        {
            _mdc = mdc;
        }
        public async Task AddUser(User user)
        {
           await _mdc.Users.AddAsync(user); 
             await _mdc.SaveChangesAsync();
        }

        public async Task<User> GetUser(UserLog logInUser)
        {
            
            var user = await _mdc.Users.FirstOrDefaultAsync(u => u.UserName == logInUser.userName && u.Password == logInUser.password);
            return user;
        }

        public async Task UpdateUser(int id, User updateUserDetails)
        {
            var user = await _mdc.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user != null)
            {
                user.UserName = updateUserDetails.UserName;
                user.Password = updateUserDetails.Password;
                user.FirstName = updateUserDetails.FirstName;
                user.LastName = updateUserDetails.LastName;
                await _mdc.SaveChangesAsync();
            }
        }
    }
}

