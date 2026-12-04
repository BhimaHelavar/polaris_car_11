using Car.Domain.Security;

namespace Car.Infrastructure.Seeding;

public sealed record SeedUser(string Id, string UserName, string DisplayName, string Role);

/// <summary>
/// The synthetic people used by every seeder, so their ids line up across slices.
/// Development only: the shared demo password is not a real secret.
/// </summary>
public static class SeedUsers
{
    public const string DemoPassword = "demo-password";

    public static readonly SeedUser Asha = new("asha", "asha", "Asha Rao", Roles.Initiator);

    public static readonly SeedUser Dev = new("dev", "dev", "Dev Menon", Roles.Owner);

    public static readonly SeedUser Ravi = new("ravi", "ravi", "Ravi Nair", Roles.Owner);

    public static readonly SeedUser Meera = new("meera", "meera", "Meera Iyer", Roles.Approver);

    public static IReadOnlyList<SeedUser> All { get; } = [Asha, Dev, Ravi, Meera];
}
