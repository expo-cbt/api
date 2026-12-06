namespace ExpoCbtApi.Features.Users.DTOs;

/// <summary>
/// DTO for user response
/// </summary>
public record UserResponse(Guid Id, string Name, string Email, DateTime CreatedAt, DateTime UpdatedAt);
