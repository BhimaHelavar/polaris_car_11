using Car.SharedKernel.Results;

namespace Car.SharedKernel.Messaging;

/// <summary>One use case = one handler. Keeps endpoints thin and handlers easy to test.</summary>
public interface ICommandHandler<in TCommand, TResponse>
{
    Task<Result<TResponse>> HandleAsync(TCommand command, CancellationToken cancellationToken);
}
