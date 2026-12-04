using Car.Application.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Car.Infrastructure.Access;

public sealed class AccessModule : IInfrastructureModule
{
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        var iterations = int.TryParse(configuration["Access:PasswordIterations"], out var configured) && configured > 0
            ? configured
            : Pbkdf2PasswordHasher.DefaultIterations;

        services.AddSingleton<IPasswordHasher>(_ => new Pbkdf2PasswordHasher(iterations));
        services.AddScoped<IUserDirectory, UserDirectory>();
        services.AddScoped<IDataSeeder, AccessSeeder>();
    }
}
