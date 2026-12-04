using System.Security.Claims;
using Car.Application.Abstractions;
using Car.Domain.Security;

namespace Car.Web.Infrastructure;

public sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public string? Id => Principal?.FindFirstValue(ClaimTypes.NameIdentifier);

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true;

    /// <summary>True when the user holds the role or a higher one (see <see cref="Roles"/>).</summary>
    public bool IsInRole(string role) =>
        Principal is not null && Roles.Satisfies(Principal.FindAll(ClaimTypes.Role).Select(c => c.Value), role);
}
