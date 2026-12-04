namespace Car.SharedKernel.Security;

/// <summary>Application-managed roles. Each role includes the one before it.</summary>
public static class Roles
{
    public const string Initiator = "Car.Initiator";
    public const string Owner = "Car.Owner";
    public const string Approver = "Car.Approver";

    private static readonly string[] Ladder = [Initiator, Owner, Approver];

    /// <summary>True when any held role is the required role or a higher one.</summary>
    public static bool Satisfies(IEnumerable<string> heldRoles, string requiredRole)
    {
        var requiredRank = Array.IndexOf(Ladder, requiredRole);
        if (requiredRank < 0)
        {
            return false;
        }

        return heldRoles.Any(held => Array.IndexOf(Ladder, held) >= requiredRank);
    }
}
