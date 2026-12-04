using Car.Application.Abstractions;
using Car.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Car.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Car")
            ?? throw new InvalidOperationException("ConnectionStrings:Car is not configured.");

        services.AddDbContext<CarDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<IAppDbContext>(provider => provider.GetRequiredService<CarDbContext>());

        var modules = typeof(DependencyInjection).Assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(IInfrastructureModule).IsAssignableFrom(t))
            .OrderBy(t => t.Name, StringComparer.Ordinal)
            .Select(t => (IInfrastructureModule)Activator.CreateInstance(t)!);

        foreach (var module in modules)
        {
            module.Register(services, configuration);
        }

        foreach (var seeder in typeof(DependencyInjection).Assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(IDataSeeder).IsAssignableFrom(t)))
        {
            services.AddScoped(typeof(IDataSeeder), seeder);
        }

        return services;
    }
}
