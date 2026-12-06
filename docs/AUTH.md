# Auth

Use JWT bearer authentication, built into ASP.NET Core (like Laravel Sanctum or Passport token auth).

- **Package:** `Microsoft.AspNetCore.Authentication.JwtBearer`
- **Register:** `AddAuthentication().AddJwtBearer(...)` with issuer, audience, and signing key in `Program.cs` (like configuring a guard in Laravel's `config/auth.php`)
- **Middleware:** `UseAuthentication()` then `UseAuthorization()` (like Laravel's `auth` middleware)
- **Protect endpoints:** `[Authorize]` attribute on controllers or actions (like `->middleware('auth:sanctum')`)
- **Login endpoint:** validate credentials, then issue a signed JWT with claims
- **Users and passwords:** ASP.NET Core Identity handles hashing, roles, and the user store (like Laravel's `Auth` plus the `User` model)
- **Roles and policies:** `[Authorize(Roles = "Admin")]` or policy-based rules (like Laravel Gates and Policies)
- **Third-party login:** Entra ID, Auth0, or Keycloak via OpenID Connect (like Laravel Socialite)

```sh
dotnet ef migrations add InitIdentity
dotnet ef database update
dotnet add package MailKit
```

```json
// appsettings.json
{
  "Jwt": {
    "Issuer": "my-api",
    "Audience": "my-api-clients",
    "Key": "replace-with-a-long-random-secret-at-least-32-chars"
  },
  "Email": {
    "Host": "smtp.yourprovider.com",
    "Port": 587,
    "Username": "your-smtp-username",
    "Password": "set-via-user-secrets-or-env",
    "FromEmail": "no-reply@yourapp.com",
    "FromName": "Your App"
  },  
  "App": {
    "Url": "https://expocbt.azurewebsites.net"
  }
}
```

```cs
// Program.cs
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    o.AddPolicy("auth", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1)
            }));
});    

builder.Services
    .AddIdentityCore<IdentityUser>(o =>
    {
        o.Password.RequiredLength = 8;
        o.User.RequireUniqueEmail = true;
        o.SignIn.RequireConfirmedEmail = true;
        o.Lockout.MaxFailedAccessAttempts = 5;
        o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });


builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Email"));
builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddAuthorization();
builder.Services.AddControllers();

var app = builder.Build();

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
```

```cs
// ~AuthDTOs.cs
using System.ComponentModel.DataAnnotations;

public record RegisterRequest(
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
```

```cs
// ~AuthController.cs
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.RateLimiting;

[ApiController]
[Route("api/auth")]
public class AuthController(
    UserManager<IdentityUser> userManager,
    IConfiguration config,
    IEmailService emailService) : ControllerBase
{
    private string FrontendUrl => config["App:Url"]!;

    // POST api/auth/register
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        var user = new IdentityUser
        {
            UserName = req.Email,
            Email = req.Email
        };

        var result = await userManager.CreateAsync(user, req.Password);
        if (!result.Succeeded)
            return BadRequest(result.Errors.Select(e => e.Description));

        await SendVerificationEmail(user);

        return Created("", new
        {
            message = "Registration successful. Check your email to verify your account."
        });
    }

    // POST api/auth/login
    [HttpPost("login")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var user = await userManager.FindByEmailAsync(req.Email);
        if (user is null)
            return Unauthorized(new { message = "Invalid credentials." });

        if (await userManager.IsLockedOutAsync(user))
            return StatusCode(423, new { message = "Account locked. Try again later." });

        if (!await userManager.CheckPasswordAsync(user, req.Password))
        {
            await userManager.AccessFailedAsync(user);
            return Unauthorized(new { message = "Invalid credentials." });
        }

        if (!user.EmailConfirmed)
            return StatusCode(403, new { message = "Please verify your email first." });

        await userManager.ResetAccessFailedCountAsync(user);

        var token = await GenerateJwt(user);
        return Ok(new { token });
    }

    // POST api/auth/forgot-password
    [HttpPost("forgot-password")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordRequest req)
    {
        var user = await userManager.FindByEmailAsync(req.Email);

        // Always return the same response so attackers can't discover which emails exist
        if (user is not null && user.EmailConfirmed)
        {
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var encoded = Encode(token);
            var link = $"{FrontendUrl}/reset-password" +
                       $"?email={Uri.EscapeDataString(req.Email)}&token={encoded}";

            await emailService.SendAsync(
                req.Email,
                "Reset your password",
                $"<p>Click <a href=\"{link}\">here</a> to reset your password.</p>");
        }

        return Ok(new { message = "If that email exists, a reset link has been sent." });
    }

    // POST api/auth/reset-password
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordRequest req)
    {
        var user = await userManager.FindByEmailAsync(req.Email);
        if (user is null || !TryDecode(req.Token, out var token))
            return BadRequest(new { message = "Invalid or expired token." });

        var result = await userManager.ResetPasswordAsync(user, token, req.NewPassword);
        if (!result.Succeeded)
            return BadRequest(result.Errors.Select(e => e.Description));

        return Ok(new { message = "Password has been reset." });
    }

    // POST api/auth/create-password
    // For logged-in users who have no password yet (invited or social-login accounts)
    [Authorize]
    [HttpPost("create-password")]
    public async Task<IActionResult> CreatePassword(CreatePasswordRequest req)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = userId is null ? null : await userManager.FindByIdAsync(userId);
        if (user is null)
            return Unauthorized();

        if (await userManager.HasPasswordAsync(user))
            return BadRequest(new { message = "Password already set. Use reset password instead." });

        var result = await userManager.AddPasswordAsync(user, req.NewPassword);
        if (!result.Succeeded)
            return BadRequest(result.Errors.Select(e => e.Description));

        return Ok(new { message = "Password created." });
    }

    // POST api/auth/verify-email
    [HttpPost("verify-email")]
    public async Task<IActionResult> VerifyEmail(VerifyEmailRequest req)
    {
        var user = await userManager.FindByIdAsync(req.UserId);
        if (user is null || !TryDecode(req.Token, out var token))
            return BadRequest(new { message = "Invalid or expired token." });

        if (user.EmailConfirmed)
            return Ok(new { message = "Email already verified." });

        var result = await userManager.ConfirmEmailAsync(user, token);
        if (!result.Succeeded)
            return BadRequest(new { message = "Invalid or expired token." });

        return Ok(new { message = "Email verified." });
    }


    // POST api/auth/resend-verification
    [HttpPost("resend-verification")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> ResendVerification(ForgotPasswordRequest req)
    {
        var user = await userManager.FindByEmailAsync(req.Email);

        if (user is not null && !user.EmailConfirmed)
            await SendVerificationEmail(user);

        return Ok(new { message = "If that account needs verification, an email has been sent." });
    }
}
```

```cs
// ~AuthHelper.cs
public class AuthHelper()
{
    private async Task SendVerificationEmail(IdentityUser user)
    {
        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var link = $"{FrontendUrl}/verify-email?userId={user.Id}&token={Encode(token)}";

        await emailService.SendAsync(
            user.Email!,
            "Verify your email",
            $"<p>Click <a href=\"{link}\">here</a> to verify your email.</p>");
    }

    private async Task<string> GenerateJwt(IdentityUser user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email!)
        };

        var roles = await userManager.GetRolesAsync(user);
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var jwt = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(jwt);
    }

    // Identity tokens contain characters that break URLs, so encode them
    private static string Encode(string token) =>
        WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));

    private static bool TryDecode(string encoded, out string token)
    {
        try
        {
            token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(encoded));
            return true;
        }
        catch (FormatException)
        {
            token = string.Empty;
            return false;
        }
    }
}
```
