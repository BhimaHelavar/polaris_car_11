using Car.Application.Messaging;
using Car.Domain.Common;
using Microsoft.Extensions.Logging.Abstractions;

namespace Car.Application.Tests;

public class LoggingCommandHandlerTests
{
    private sealed record Ping(string Text);

    private sealed class FakeHandler(Result<string> result) : ICommandHandler<Ping, string>
    {
        public Task<Result<string>> HandleAsync(Ping command, CancellationToken cancellationToken) =>
            Task.FromResult(result);
    }

    [Fact]
    public async Task Decorator_returns_the_inner_result_unchanged()
    {
        var decorated = new LoggingCommandHandler<Ping, string>(
            new FakeHandler(Result.Success("ok")),
            NullLogger<LoggingCommandHandler<Ping, string>>.Instance);

        var result = await decorated.HandleAsync(new Ping("hi"), CancellationToken.None);

        Assert.Equal("ok", result.Value);
    }

    [Fact]
    public async Task Decorator_passes_failures_through()
    {
        var decorated = new LoggingCommandHandler<Ping, string>(
            new FakeHandler(Result.Failure<string>(Error.Validation("bad", "Bad input."))),
            NullLogger<LoggingCommandHandler<Ping, string>>.Instance);

        var result = await decorated.HandleAsync(new Ping("hi"), CancellationToken.None);

        Assert.Equal("bad", result.Error!.Code);
    }
}
