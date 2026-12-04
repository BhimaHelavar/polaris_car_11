using Car.Application;
using Car.Infrastructure;
using Car.Infrastructure.Persistence;
using Car.Web.Endpoints;
using Car.Web.Infrastructure;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCarPlatform();
builder.Services.AddCarAuthentication();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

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

// Sign-in and sign-out sit outside /api (see IAnonymousEndpointGroup).
app.MapAnonymousEndpointGroups();

// Health endpoints are the only anonymous routes besides the Angular files.
app.MapHealthChecks("/health", new HealthCheckOptions { Predicate = _ => false }).AllowAnonymous();
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") }).AllowAnonymous();

// Angular routes fall back to index.html. API and health paths never do.
app.MapFallbackToFile("{*path:regex(^(?!api/|health).*$)}", "index.html").AllowAnonymous();

// Create the database (see docs/decisions/0002) and fill it with synthetic data.
// Development and Testing only; seeders are safe to run again.
if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Testing"))
{
    using (var scope = app.Services.CreateScope())
    {
        scope.ServiceProvider.GetRequiredService<CarDbContext>().Database.EnsureCreated();
    }

    await app.Services.SeedDevelopmentDataAsync();
}

app.Run();

public partial class Program
{
}
