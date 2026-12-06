using ExpoCbtApi.Features.Users.DTOs;

namespace ExpoCbtApi.Features.Users;

public interface IUserService
{
    Task<UserResponse?> GetUserByIdAsync(int id);
    Task<IEnumerable<UserResponse>> GetAllUsersAsync();
    Task<UserResponse> CreateUserAsync(CreateUserRequest createUserResponse);
    Task<UserResponse?> UpdateUserAsync(int id, UpdateUserRequest updateUserResponse);
    Task<bool> DeleteUserAsync(int id);
}
