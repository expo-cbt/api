using Microsoft.AspNetCore.Mvc;
using FluentValidation;
using ExpoCbtApi.Features.Users.DTOs;

namespace ExpoCbtApi.Features.Users;

[ApiController]
[Route("api/[controller]")]
public class UsersController() : ControllerBase
{

    [HttpPost]
    public async Task<IActionResult> Create(
       CreateUserRequest req,
       IValidator<CreateUserRequest> val,
       CancellationToken ct)
    {
        var result = await val.ValidateAsync(req, ct);

        if (!result.IsValid)
            return ValidationProblem(new ValidationProblemDetails(result.ToDictionary()));

        return Ok(req);
    }
}