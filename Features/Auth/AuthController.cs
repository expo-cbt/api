using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using ExpoCbtApi.Shared.Services;
using ExpoCbtApi.Features.Auth.DTOs;

namespace ExpoCbtApi.Features.Auth;

[ApiController]
[Route("api/[controller]")]
public class AuthController(UserManager<IdentityUser> userManager, IJwtService jwtService) : ControllerBase
{

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        var user = new IdentityUser { UserName = req.Email, Email = req.Email };
        var result = await userManager.CreateAsync(user, req.Password);

        if (!result.Succeeded)
            return BadRequest(result.Errors.Select(e => e.Description));

        return Ok(new { message = "Registered successfully" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var user = await userManager.FindByEmailAsync(req.Email);

        if (user is null || !await userManager.CheckPasswordAsync(user, req.Password))
            return Unauthorized(new { message = "Invalid credentials" });

        return Ok(new { token = jwtService.GenerateToken(user) });
    }
}