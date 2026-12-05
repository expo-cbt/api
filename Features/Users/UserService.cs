using ExpoCbtApi.Features.Users.DTOs;
using ExpoCbtApi.Shared.Exceptions;

namespace ExpoCbtApi.Features.Users;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository)
    {
        _repository = repository;
    }

    public async Task<UserResponseDto?> GetUserByIdAsync(int id)
    {
        var user = await _repository.GetByIdAsync(id);
        if (user == null)
            throw new NotFoundException($"User with ID {id} not found");
        return MapToDto(user);
    }

    public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync()
    {
        var users = await _repository.GetAllAsync();
        return users.Select(MapToDto);
    }

    public async Task<UserResponseDto> CreateUserAsync(CreateUserDto createUserDto)
    {
        var emailExists = await _repository.ExistsByEmailAsync(createUserDto.Email);
        if (emailExists)
            throw new ConflictException($"Email {createUserDto.Email} already exists");

        var user = new User { Name = createUserDto.Name, Email = createUserDto.Email };
        var created = await _repository.CreateAsync(user);
        return MapToDto(created);
    }

    public async Task<UserResponseDto?> UpdateUserAsync(int id, UpdateUserDto updateUserDto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null)
            throw new NotFoundException($"User with ID {id} not found");

        var user = new User { Name = updateUserDto.Name, Email = updateUserDto.Email };
        var updated = await _repository.UpdateAsync(id, user);
        return updated == null ? null : MapToDto(updated);
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        var exists = await _repository.GetByIdAsync(id);
        if (exists == null)
            throw new NotFoundException($"User with ID {id} not found");
        return await _repository.DeleteAsync(id);
    }

    private static UserResponseDto MapToDto(User user) =>
        new(user.Id, user.Name, user.Email, user.CreatedAt, user.UpdatedAt);
}
