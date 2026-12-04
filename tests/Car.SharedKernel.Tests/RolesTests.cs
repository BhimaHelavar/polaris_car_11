using Car.SharedKernel.Security;

namespace Car.SharedKernel.Tests;

public class RolesTests
{
    [Theory]
    [InlineData(Roles.Initiator, Roles.Initiator, true)]
    [InlineData(Roles.Owner, Roles.Initiator, true)]
    [InlineData(Roles.Approver, Roles.Owner, true)]
    [InlineData(Roles.Initiator, Roles.Owner, false)]
    [InlineData(Roles.Owner, Roles.Approver, false)]
    public void Higher_roles_include_lower_ones(string held, string required, bool expected)
    {
        Assert.Equal(expected, Roles.Satisfies([held], required));
    }

    [Fact]
    public void A_user_with_no_role_satisfies_nothing()
    {
        Assert.False(Roles.Satisfies([], Roles.Initiator));
    }

    [Fact]
    public void An_unknown_required_role_is_never_satisfied()
    {
        Assert.False(Roles.Satisfies([Roles.Approver], "Car.Unknown"));
    }
}
