using Car.Domain.Access;
using Car.Domain.Security;

namespace Car.Domain.Tests;

public class AppUserTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 4, 10, 0, 0, TimeSpan.Zero);

    private static AppUser NewUser(string role = Roles.Initiator) => AppUser.Create("Asha.Initiator", "Asha Rao", role, "hash");

    [Fact]
    public void User_name_is_stored_lower_case()
    {
        Assert.Equal("asha.initiator", NewUser().UserName);
    }

    [Fact]
    public void Unknown_role_is_rejected()
    {
        Assert.Throws<ArgumentException>(() => AppUser.Create("x", "X", "Car.Admin", "hash"));
    }

    [Fact]
    public void A_user_with_no_role_is_allowed()
    {
        Assert.Equal(string.Empty, NewUser(string.Empty).Role);
    }

    [Fact]
    public void Fifth_failure_locks_for_fifteen_minutes()
    {
        var user = NewUser();

        for (var i = 0; i < AppUser.MaxFailedAttempts - 1; i++)
        {
            user.RegisterFailure(Now);
            Assert.False(user.IsLocked(Now));
        }

        user.RegisterFailure(Now);

        Assert.True(user.IsLocked(Now));
        Assert.True(user.IsLocked(Now.AddMinutes(14)));
        Assert.False(user.IsLocked(Now.AddMinutes(16)));
    }

    [Fact]
    public void Success_clears_failures_and_lock()
    {
        var user = NewUser();
        for (var i = 0; i < AppUser.MaxFailedAttempts; i++)
        {
            user.RegisterFailure(Now);
        }

        user.RegisterSuccess();

        Assert.False(user.IsLocked(Now));
        Assert.Equal(0, user.FailedAttempts);
    }
}
