using Car.Application.Activity;
using Car.Application.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Car.Application.Tests;

public class HandlerRegistrationTests
{
    [Fact]
    public void Handlers_are_found_automatically_and_wrapped_in_the_logging_decorator()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddApplication();

        var descriptor = services.Single(d =>
            d.ServiceType == typeof(ICommandHandler<GetCarHistoryQuery, IReadOnlyList<HistoryItem>>));

        Assert.NotNull(descriptor.ImplementationFactory);
        Assert.Contains(
            services,
            d => d.ServiceType == typeof(GetCarHistoryHandler) && d.Lifetime == ServiceLifetime.Scoped);
    }
}
