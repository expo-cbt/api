using ExpoCbtApi.Features.Users.DTOs;
using ExpoCbtApi.Shared.Exceptions;

namespace ExpoCbtApi.Features.Users;

public class UserService(IUserRepository repository) : IUserService
{
    private readonly IUserRepository _rep = repository;

    public async Task<UserResponseDto?> GetUserByIdAsync(int id)
    {
        var user = await _rep.GetByIdAsync(id);
        if (user == null)
            throw new NotFoundException($"User with ID {id} not found");
        return MapToDto(user);
    }

    public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync()
    {
        var users = await _rep.GetAllAsync();
        return users.Select(MapToDto);
    }

    public async Task<UserResponseDto> CreateUserAsync(CreateUserDto createUserDto)
    {
        var emailExists = await _rep.ExistsByEmailAsync(createUserDto.Email);
        if (emailExists)
            throw new ConflictException($"Email {createUserDto.Email} already exists");

        var user = new User { Name = createUserDto.Name, Email = createUserDto.Email };
        var created = await _rep.CreateAsync(user);
        return MapToDto(created);
    }

    public async Task<UserResponseDto?> UpdateUserAsync(int id, UpdateUserDto updateUserDto)
    {
        var existing = await _rep.GetByIdAsync(id);
        if (existing == null)
            throw new NotFoundException($"User with ID {id} not found");

        var user = new User { Name = updateUserDto.Name, Email = updateUserDto.Email };
        var updated = await _rep.UpdateAsync(id, user);
        return updated == null ? null : MapToDto(updated);
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var exists = await _rep.GetByIdAsync(id);
        if (exists == null)
            throw new NotFoundException($"User with ID {id} not found");
        return await _rep.DeleteAsync(id);
    }

    private static UserResponseDto MapToDto(User user) =>
        new(user.Id, user.Name, user.Email, user.CreatedAt, user.UpdatedAt);
}
