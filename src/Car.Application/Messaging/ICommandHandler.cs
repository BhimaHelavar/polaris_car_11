using Car.Domain.Common;

namespace Car.Application.Messaging;

/// <summary>One use case (command or query) = one handler. Endpoints stay thin and call a handler.</summary>
public interface ICommandHandler<in TCommand, TResponse>
{
    Task<Result<TResponse>> HandleAsync(TCommand command, CancellationToken cancellationToken);
}
