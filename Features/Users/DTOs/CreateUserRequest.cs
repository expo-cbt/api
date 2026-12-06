namespace ExpoCbtApi.Features.Users.DTOs;

/// <summary>
/// DTO for creating a new user
/// </summary>
public record CreateUserRequest(string Name, string Email);
