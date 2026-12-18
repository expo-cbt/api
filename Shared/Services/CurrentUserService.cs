using System.Security.Claims;

namespace ExpoCbtApi.Shared.Services;

public interface ICurrentUserService
{
    string? Id { get; }
}

public class CurrentUserService(IHttpContextAccessor accessor) : ICurrentUserService
{
    public string? Id =>
        accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
}