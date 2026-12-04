using Car.Application.Access;
using Car.Domain.Access;
using Car.Domain.Security;
using Car.Infrastructure.Access;
using Microsoft.Extensions.Logging.Abstractions;

namespace Car.Infrastructure.Tests.Access;

public sealed class SignInHandlerTests : IDisposable
{
    private static readonly DateTimeOffset Now = new(2026, 12, 4, 10, 0, 0, TimeSpan.Zero);
    private readonly SqliteFixture _fixture = new();
    private readonly Pbkdf2PasswordHasher _hasher = new(1000);

    public SignInHandlerTests()
    {
        using var db = _fixture.CreateContext();
        db.Set<AppUser>().Add(AppUser.Create("asha.initiator", "Asha Rao", Roles.Initiator, _hasher.Hash("right-password")));
        db.SaveChanges();
    }

    public void Dispose() => _fixture.Dispose();

    private async Task<Car.Domain.Common.Result<SignedInUser>> SignInAsync(string userName, string password)
    {
        await using var db = _fixture.CreateContext();
        var handler = new SignInHandler(db, _hasher, new FixedClock(Now), NullLogger<SignInHandler>.Instance);
        return await handler.HandleAsync(new SignInCommand(userName, password), CancellationToken.None);
    }

    [Fact]
    public async Task Right_password_signs_in_and_ignores_name_case()
    {
        var result = await SignInAsync("Asha.Initiator", "right-password");

        Assert.True(result.IsSuccess);
        Assert.Equal(Roles.Initiator, result.Value.Role);
    }

    [Fact]
    public async Task Wrong_password_and_unknown_user_give_the_same_error()
    {
        var wrong = await SignInAsync("asha.initiator", "nope");
        var unknown = await SignInAsync("nobody", "nope");

        Assert.Equal(AccessErrors.InvalidCredentials, wrong.Error);
        Assert.Equal(AccessErrors.InvalidCredentials, unknown.Error);
    }

    [Fact]
    public async Task Blank_input_is_refused_without_a_lookup()
    {
        Assert.Equal(AccessErrors.InvalidCredentials, (await SignInAsync(" ", "x")).Error);
        Assert.Equal(AccessErrors.InvalidCredentials, (await SignInAsync("asha.initiator", string.Empty)).Error);
    }

    [Fact]
    public async Task Five_wrong_passwords_lock_the_account_even_for_the_right_one()
    {
        for (var i = 0; i < AppUser.MaxFailedAttempts; i++)
        {
            await SignInAsync("asha.initiator", "nope");
        }

        var result = await SignInAsync("asha.initiator", "right-password");

        Assert.Equal(AccessErrors.Locked, result.Error);
    }

    [Fact]
    public async Task User_directory_finds_an_active_user_and_not_a_stranger()
    {
        await using var db = _fixture.CreateContext();
        var id = db.Set<AppUser>().Single().Id;
        var directory = new UserDirectory(db);

        Assert.Equal("Asha Rao", (await directory.FindAsync(id, CancellationToken.None))?.DisplayName);
        Assert.Null(await directory.FindAsync("missing", CancellationToken.None));
    }
}
