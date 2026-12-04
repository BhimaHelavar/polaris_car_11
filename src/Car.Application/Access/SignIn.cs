using Car.Application.Abstractions;
using Car.Application.Messaging;
using Car.Domain.Access;
using Car.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Car.Application.Access;

public sealed record SignInCommand(string UserName, string Password);

public sealed record SignedInUser(string Id, string DisplayName, string Role);

public sealed class SignInHandler(
    IAppDbContext db,
    IPasswordHasher hasher,
    TimeProvider clock,
    ILogger<SignInHandler> logger)
    : ICommandHandler<SignInCommand, SignedInUser>
{
    public async Task<Result<SignedInUser>> HandleAsync(SignInCommand command, CancellationToken cancellationToken)
    {
        var userName = command.UserName.Trim().ToLowerInvariant();
        if (userName.Length == 0 || command.Password.Length == 0)
        {
            return Result.Failure<SignedInUser>(AccessErrors.InvalidCredentials);
        }

        var now = clock.GetUtcNow();
        var user = await db.Set<AppUser>().FirstOrDefaultAsync(u => u.UserName == userName, cancellationToken);

        if (user is null || !user.IsActive)
        {
            // Do the same work as a real check so response time does not reveal which user names exist.
            hasher.Verify(command.Password, hasher.DummyHash);
            return Result.Failure<SignedInUser>(AccessErrors.InvalidCredentials);
        }

        if (user.IsLocked(now))
        {
            return Result.Failure<SignedInUser>(AccessErrors.Locked);
        }

        if (!hasher.Verify(command.Password, user.PasswordHash))
        {
            user.RegisterFailure(now);
            await db.SaveChangesAsync(cancellationToken);
            logger.LogWarning("Sign-in failed for user {UserId}", user.Id);
            return Result.Failure<SignedInUser>(user.IsLocked(now) ? AccessErrors.Locked : AccessErrors.InvalidCredentials);
        }

        user.RegisterSuccess();
        await db.SaveChangesAsync(cancellationToken);
        return Result.Success(new SignedInUser(user.Id, user.DisplayName, user.Role));
    }
}
