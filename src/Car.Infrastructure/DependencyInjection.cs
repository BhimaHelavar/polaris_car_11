using Car.Application.Abstractions;
using Car.Infrastructure.Activity;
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
        services.AddScoped<IActivityRecorder, ActivityRecorder>();
        return services;
    }
}
