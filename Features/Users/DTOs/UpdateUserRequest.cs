namespace ExpoCbtApi.Features.Users.DTOs;

/// <summary>
/// DTO for updating an existing user
/// </summary>
public record UpdateUserRequest(string Name, string Email);
