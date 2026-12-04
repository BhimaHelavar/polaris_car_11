using System.Reflection;
using Car.Application.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace Car.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Finds every <see cref="ICommandHandler{TCommand,TResponse}"/> in this assembly and registers it
    /// wrapped in the logging decorator. A slice owner only adds a handler class; nothing else to edit.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        return services.AddCommandHandlersFrom(typeof(DependencyInjection).Assembly);
    }

    public static IServiceCollection AddCommandHandlersFrom(this IServiceCollection services, Assembly assembly)
    {
        foreach (var handlerType in assembly.GetTypes().Where(t => t is { IsClass: true, IsAbstract: false }))
        {
            var contracts = handlerType.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ICommandHandler<,>));

            foreach (var contract in contracts)
            {
                var decorator = typeof(LoggingCommandHandler<,>).MakeGenericType(contract.GetGenericArguments());
                var concrete = handlerType;

                services.AddScoped(concrete);
                services.AddScoped(
                    contract,
                    provider => ActivatorUtilities.CreateInstance(provider, decorator, provider.GetRequiredService(concrete)));
            }
        }

        return services;
    }
}
