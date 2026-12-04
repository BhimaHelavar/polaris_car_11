using Car.Application;
using Car.Evidence;
using Car.Infrastructure;
using Car.Infrastructure.Persistence;
using Car.Web.Endpoints;
using Car.Web.Infrastructure;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCarPlatform();
builder.Services.AddCarAuthentication();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddEvidence(builder.Configuration);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseHttpsRedirection();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

// Every /api/* route is authenticated here, in one place, and again by the fallback policy.
var api = app.MapGroup("/api/v1").RequireAuthorization();
api.MapEndpointGroups();
api.MapEvidenceEndpoints();

// Sign-in and sign-out sit outside /api (see IAnonymousEndpointGroup).
app.MapAnonymousEndpointGroups();

// Health endpoints are the only anonymous routes besides the Angular files.
app.MapHealthChecks("/health", new HealthCheckOptions { Predicate = _ => false }).AllowAnonymous();
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") }).AllowAnonymous();

// Angular routes fall back to index.html. API and health paths never do.
app.MapFallbackToFile("{*path:regex(^(?!api/|health).*$)}", "index.html").AllowAnonymous();

// Create the database (see docs/decisions/0002) and fill it with synthetic data. Seeders are safe to run again.
// Runs in Development and Testing, and in any environment when Database:SeedOnStart is true (the local default).
if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Testing") || app.Configuration.GetValue<bool>("Database:SeedOnStart"))
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<CarDbContext>();
        db.Database.EnsureCreated();
        app.Logger.LogInformation("Database {Database} is ready.", db.Database.GetDbConnection().Database);
    }

    await app.Services.SeedDevelopmentDataAsync();
    app.Logger.LogInformation("Seed data is in place.");
}

app.Run();

public partial class Program
{
}
