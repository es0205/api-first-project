using DTOs;
using Entities;

namespace Repositories
{
    public interface IUserRepository
    {
        Task AddUser(UserRequestDto user);
        Task<UserResponseDto> GetUser(UserLog logInUser);
        Task UpdateUser(int id, UserRequestDto updateUserDetails);
    }
}