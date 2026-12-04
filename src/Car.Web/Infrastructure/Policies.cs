using System.Security.Claims;
using Car.Domain.Security;
using Microsoft.AspNetCore.Authorization;

namespace Car.Web.Infrastructure;

/// <summary>Role policies for endpoints. A higher role passes a lower policy (Approver passes RequireOwner).</summary>
public static class Policies
{
    public const string Initiator = "RequireInitiator";
    public const string Owner = "RequireOwner";
    public const string Approver = "RequireApprover";
}

public sealed record RoleAtLeastRequirement(string Role) : IAuthorizationRequirement;

public sealed class RoleAtLeastHandler : AuthorizationHandler<RoleAtLeastRequirement>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, RoleAtLeastRequirement requirement)
    {
        var held = context.User.FindAll(ClaimTypes.Role).Select(c => c.Value);
        if (Roles.Satisfies(held, requirement.Role))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
