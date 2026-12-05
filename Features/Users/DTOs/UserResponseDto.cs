namespace ExpoCbtApi.Features.Users.DTOs;

/// <summary>
/// DTO for user response
/// </summary>
public record UserResponseDto(int Id, string Name, string Email, DateTime CreatedAt, DateTime UpdatedAt);
