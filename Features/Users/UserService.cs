using ExpoCbtApi.Features.Users.DTOs;
using ExpoCbtApi.Shared.Exceptions;

namespace ExpoCbtApi.Features.Users;

public class UserService(IUserRepository repository) : IUserService
{
    private readonly IUserRepository _repo = repository;

    public async Task<UserResponse?> GetUserByIdAsync(int id)
    {
        var user = await _repo.GetByIdAsync(id);
        if (user == null)
            throw new NotFoundException($"User with ID {id} not found");
        return MapToDto(user);
    }

    public async Task<IEnumerable<UserResponse>> GetAllUsersAsync()
    {
        var users = await _repo.GetAllAsync();
        return users.Select(MapToDto);
    }

    public async Task<UserResponse> CreateUserAsync(CreateUserRequest createUserResponse)
    {
        var emailExists = await _repo.ExistsByEmailAsync(createUserResponse.Email);
        if (emailExists)
            throw new ConflictException($"Email {createUserResponse.Email} already exists");

        var user = new User { Name = createUserResponse.Name, Email = createUserResponse.Email };
        var created = await _repo.CreateAsync(user);
        return MapToDto(created);
    }

    public async Task<UserResponse?> UpdateUserAsync(int id, UpdateUserRequest updateUserResponse)
    {
        var existing = await _repo.GetByIdAsync(id);
        if (existing == null)
            throw new NotFoundException($"User with ID {id} not found");

        var user = new User { Name = updateUserResponse.Name, Email = updateUserResponse.Email };
        var updated = await _repo.UpdateAsync(id, user);
        return updated == null ? null : MapToDto(updated);
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var exists = await _repo.GetByIdAsync(id);
        if (exists == null)
            throw new NotFoundException($"User with ID {id} not found");
        return await _repo.DeleteAsync(id);
    }

    private static UserResponse MapToDto(User user) =>
        new(user.Id, user.Name, user.Email, user.CreatedAt, user.UpdatedAt);
}
