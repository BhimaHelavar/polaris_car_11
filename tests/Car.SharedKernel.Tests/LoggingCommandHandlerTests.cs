using Car.SharedKernel.Messaging;
using Car.SharedKernel.Results;
using Microsoft.Extensions.Logging.Abstractions;

namespace Car.SharedKernel.Tests;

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
        var inner = new FakeHandler(Result.Success("ok"));
        var decorated = new LoggingCommandHandler<Ping, string>(
            inner, NullLogger<LoggingCommandHandler<Ping, string>>.Instance);

        var result = await decorated.HandleAsync(new Ping("hi"), CancellationToken.None);

        Assert.Equal("ok", result.Value);
    }

    [Fact]
    public async Task Decorator_passes_failures_through()
    {
        var inner = new FakeHandler(Result.Failure<string>(Error.Validation("bad", "Bad input.")));
        var decorated = new LoggingCommandHandler<Ping, string>(
            inner, NullLogger<LoggingCommandHandler<Ping, string>>.Instance);

        var result = await decorated.HandleAsync(new Ping("hi"), CancellationToken.None);

        Assert.Equal("bad", result.Error!.Code);
    }
}
