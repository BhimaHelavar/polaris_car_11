using System.Security.Claims;
using Car.Application.Abstractions;
using Car.Application.Access;
using Car.Application.Messaging;
using Car.Web.Infrastructure;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Car.Web.Endpoints.Access;

public sealed record LoginRequest(string? UserName, string? Password);

/// <summary>Sign-in and sign-out. Outside /api, so the "no anonymous /api" rule stays absolute.</summary>
public sealed class AuthEndpoints : IAnonymousEndpointGroup
{
    public void Map(IEndpointRouteBuilder app)
    {
        var auth = app.MapGroup("/auth").WithTags("Access");

        auth.MapPost(
                "/login",
                async (
                    LoginRequest request,
                    ICommandHandler<SignInCommand, SignedInUser> handler,
                    HttpContext http,
                    CancellationToken cancellationToken) =>
                {
                    var result = await handler.HandleAsync(
                        new SignInCommand(request.UserName ?? string.Empty, request.Password ?? string.Empty),
                        cancellationToken);

                    if (result.IsFailure)
                    {
                        return result.Error!.ToProblem();
                    }

                    var user = result.Value;
                    var claims = new List<Claim>
                    {
                        new(ClaimTypes.NameIdentifier, user.Id),
                        new(ClaimTypes.Name, user.DisplayName),
                    };
                    if (user.Role.Length > 0)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, user.Role));
                    }

                    var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));
                    await http.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                    return Results.Ok(new UserRef(user.Id, user.DisplayName, user.Role));
                })
            .AllowAnonymous();

        auth.MapPost(
                "/logout",
                async (HttpContext http) =>
                {
                    await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                    return Results.NoContent();
                })
            .RequireAuthorization();
    }
}
