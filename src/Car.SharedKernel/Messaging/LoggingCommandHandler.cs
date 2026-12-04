using Car.SharedKernel.Results;
using Microsoft.Extensions.Logging;

namespace Car.SharedKernel.Messaging;

/// <summary>
/// Decorator pattern: wraps any handler to log the outcome without changing the handler.
/// Never logs the command content, because commands can hold long text.
/// </summary>
public sealed class LoggingCommandHandler<TCommand, TResponse>(
    ICommandHandler<TCommand, TResponse> inner,
    ILogger<LoggingCommandHandler<TCommand, TResponse>> logger)
    : ICommandHandler<TCommand, TResponse>
{
    public async Task<Result<TResponse>> HandleAsync(TCommand command, CancellationToken cancellationToken)
    {
        var name = typeof(TCommand).Name;
        var result = await inner.HandleAsync(command, cancellationToken);

        if (result.IsSuccess)
        {
            logger.LogInformation("Command {Command} succeeded", name);
        }
        else
        {
            logger.LogWarning("Command {Command} failed with {ErrorCode}", name, result.Error!.Code);
        }

        return result;
    }
}
