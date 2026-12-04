using Car.Application.Abstractions;
using Car.Domain.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

namespace Car.Web.Infrastructure;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Cookie sign-in that answers 401 and 403 for the API instead of redirecting.
    /// Sessions slide for 30 minutes of inactivity and end after 8 hours no matter what.
    /// </summary>
    public static IServiceCollection AddCarAuthentication(this IServiceCollection services)
    {
        services
            .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = "car.session";
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Strict;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                options.ExpireTimeSpan = SessionLifetime.Idle;
                options.SlidingExpiration = true;
                options.Events.OnRedirectToLogin = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    return Task.CompletedTask;
                };
                options.Events.OnRedirectToAccessDenied = context =>
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    return Task.CompletedTask;
                };
                options.Events.OnValidatePrincipal = async context =>
                {
                    var clock = context.HttpContext.RequestServices.GetRequiredService<TimeProvider>();
                    var issued = context.Properties.IssuedUtc;
                    if (issued is not null && issued.Value.Add(SessionLifetime.Absolute) < clock.GetUtcNow())
                    {
                        context.RejectPrincipal();
                        await context.HttpContext.SignOutAsync();
                    }
                };
            });

        services.AddSingleton<IAuthorizationHandler, RoleAtLeastHandler>();

        // Deny by default: anything without an explicit rule needs a signed-in user.
        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())
            .AddPolicy(Policies.Initiator, p => p.RequireAuthenticatedUser().AddRequirements(new RoleAtLeastRequirement(Roles.Initiator)))
            .AddPolicy(Policies.Owner, p => p.RequireAuthenticatedUser().AddRequirements(new RoleAtLeastRequirement(Roles.Owner)))
            .AddPolicy(Policies.Approver, p => p.RequireAuthenticatedUser().AddRequirements(new RoleAtLeastRequirement(Roles.Approver)));

        return services;
    }

    public static IServiceCollection AddCarPlatform(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpCurrentUser>();
        services.AddProblemDetails();
        services.AddHealthChecks()
            .AddCheck<DatabaseHealthCheck>("database", tags: ["ready"]);
        return services;
    }
}

public static class SessionLifetime
{
    public static readonly TimeSpan Idle = TimeSpan.FromMinutes(30);
    public static readonly TimeSpan Absolute = TimeSpan.FromHours(8);
}
