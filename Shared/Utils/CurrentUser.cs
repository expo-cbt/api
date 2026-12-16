using System.Security.Claims;

namespace ExpoCbtApi.Shared.Utils;

public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public string? Id =>
        accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
}