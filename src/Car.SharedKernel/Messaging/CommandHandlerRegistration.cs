using Microsoft.Extensions.DependencyInjection;

namespace Car.SharedKernel.Messaging;

public static class CommandHandlerRegistration
{
    /// <summary>Registers a handler and wraps it with the logging decorator.</summary>
    public static IServiceCollection AddCommandHandler<TCommand, TResponse, THandler>(this IServiceCollection services)
        where THandler : class, ICommandHandler<TCommand, TResponse>
    {
        services.AddScoped<THandler>();
        services.AddScoped<ICommandHandler<TCommand, TResponse>>(provider =>
            ActivatorUtilities.CreateInstance<LoggingCommandHandler<TCommand, TResponse>>(
                provider,
                provider.GetRequiredService<THandler>()));
        return services;
    }
}
