using Car.Application.Abstractions;
using Car.Application.Messaging;
using Car.Domain.Common;

namespace Car.Application.Access;

public sealed record GetMeQuery;

/// <summary>Who am I? Answers from the session, then confirms the person still exists and is active.</summary>
public sealed class GetMeHandler(ICurrentUser currentUser, IUserDirectory directory)
    : ICommandHandler<GetMeQuery, UserRef>
{
    public async Task<Result<UserRef>> HandleAsync(GetMeQuery query, CancellationToken cancellationToken)
    {
        if (currentUser.Id is null)
        {
            return Result.Failure<UserRef>(AccessErrors.SessionInvalid);
        }

        var user = await directory.FindAsync(currentUser.Id, cancellationToken);
        return user is null
            ? Result.Failure<UserRef>(AccessErrors.SessionInvalid)
            : Result.Success(user);
    }
}
