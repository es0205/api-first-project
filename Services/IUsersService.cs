using Entities;
using DTOs;
namespace Services
{
    public interface IUsersService
    {
        Task AddUser(UserRequestDto user);
        Task<UserResponseDto> GetUser(UserLog logInUser);
        Task UpdateUser(int id, UserRequestDto updateUserDetails);
    }
}