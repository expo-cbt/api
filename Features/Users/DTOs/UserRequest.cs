using ExpoCbtApi.Data.Entities;

namespace ExpoCbtApi.Features.Users.DTOs;
public class CreateUserRequest
{
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    public UserCompany? Company { get; set; }
}