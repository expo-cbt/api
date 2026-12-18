using System.ComponentModel.DataAnnotations;

namespace ExpoCbtApi.Features.Auth.DTOs;

public record RegisterRequest(
    [Required, StringLength(50, MinimumLength = 3)] string Name,
    [Required, EmailAddress] string Email,
    [Required] string Password);

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public record ForgotPasswordRequest(
    [Required, EmailAddress] string Email);

public record ResetPasswordRequest(
    [Required, EmailAddress] string Email,
    [Required] string Token,
    [Required] string NewPassword);

public record CreatePasswordRequest(
    [Required] string NewPassword);

public record VerifyEmailRequest(
    [Required] string UserId,
    [Required] string Token);