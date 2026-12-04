using Car.Application;
using Car.Evidence.Application;
using Car.Evidence.Endpoints;
using Car.Evidence.Infrastructure;
using Car.Infrastructure;
using Car.Infrastructure.Persistence;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Car.Evidence;

/// <summary>
/// The two calls Car.Web makes to plug the Evidence slice in. Everything else about the slice
/// (rules, use cases, table, file store, routes) lives in this project.
/// </summary>
public static class EvidenceModule
{
    /// <summary>Registers the use cases, the private file store and the Attachments table mapping.</summary>
    public static IServiceCollection AddEvidence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddCommandHandlersFrom(typeof(EvidenceModule).Assembly);

        // Private folder next to the app, never under wwwroot. Override with Evidence:StorePath.
        var folder = configuration["Evidence:StorePath"]
            ?? Path.Combine(AppContext.BaseDirectory, "App_Data", "attachments");

        if (Path.GetFullPath(folder).Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            .Contains("wwwroot", StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Evidence:StorePath must not be inside wwwroot.");
        }

        services.AddScoped<IDataSeeder, EvidenceSeeder>();
        services.AddSingleton<IFileStore>(_ => new LocalFileStore(folder));

        // Adds the Attachments table to the shared CarDbContext without editing it.
        services.ConfigureDbContext<CarDbContext>(options =>
            options.ReplaceService<IModelCustomizer, EvidenceModelCustomizer>());

        return services;
    }

    /// <summary>Maps the Evidence routes on the shared, authenticated <c>/api/v1</c> group.</summary>
    public static RouteGroupBuilder MapEvidenceEndpoints(this RouteGroupBuilder api)
    {
        EvidenceEndpoints.Map(api);
        return api;
    }
}
